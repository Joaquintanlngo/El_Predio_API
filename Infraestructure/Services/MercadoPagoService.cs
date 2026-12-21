using Application.Interfaces;
using Application.Models.Request;
using Domain.Constants;
using Domain.Entities;
using Domain.Interfaces;
using MercadoPago.Client.Preference;
using MercadoPago.Config;
using MercadoPago.Resource.Preference;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Infrastructure.Services
{
    public class MercadoPagoService : IMercadoPagoService
    {
        private readonly IConfiguration _config;
        private readonly IReservationService _reservationService;
        private readonly IReservationRepository _reservationRepository;
        private readonly ICourtRepository _courtRepository;

        public MercadoPagoService(IConfiguration configuration, IReservationService reservationService, IReservationRepository reservationRepository, ICourtRepository courtRepository)
        {
            _config = configuration;
            _reservationService = reservationService;
            _reservationRepository = reservationRepository;
            _courtRepository = courtRepository;
        }
        public async Task<string> CreatePaymentAsync(decimal price, string title, string successUrl, string date, string time, int clientId, int courtId)
        {
            var parsedDate = DateOnly.ParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture);
            var parsedTime = TimeSpan.Parse(time, CultureInfo.InvariantCulture);

            BookingRules.Validate(parsedDate, parsedTime);

            var reservation = await _reservationRepository.GetReservationByCourtDayTime(courtId, parsedDate, parsedTime);

            if (reservation != null) throw new Exception("La reserva ya está ocupada");

            var client = new PreferenceClient();
            var now = DateTime.UtcNow;

            var request = new PreferenceRequest
            {
                Items = new List<PreferenceItemRequest> {
                new PreferenceItemRequest {
                        Title = title,
                        Quantity = 1,
                        UnitPrice = price,
                    }
                },
                BackUrls = new PreferenceBackUrlsRequest { Success = successUrl },
                AutoReturn = "approved",
                NotificationUrl = "https://7dfffcc0715b.ngrok-free.app/api/MercadoPago",
                ExpirationDateFrom = now,
                ExpirationDateTo = now.AddMinutes(5)
            };

            // ✅ Primero se crea la preferencia
            var preference = await client.CreateAsync(request);

            // ✅ Luego se crea la reserva pendiente, con el PreferenceId
            var newReservation = new ReservationRequest
            {
                Date = date,
                Time = time,
                ClientId = clientId,
                CourtId = courtId,
                PreferenceId = preference.Id // importante!
            };

            try
            {
                await _reservationService.CreateReservation(newReservation);
            }
            catch (DbUpdateException)
            {
                // El índice único rechazó la reserva: otra persona tomó el horario
                // entre el chequeo de arriba y este insert.
                throw new Exception("Ese horario acaba de ser reservado por otra persona.");
            }

            return preference.InitPoint;
        }


        public async Task<CheckoutResponse> CreateCheckoutAsync(int clientId, CheckoutRequest request)
        {
            // 1. Validar fecha y hora
            var date = DateOnly.ParseExact(request.Date, "yyyy-MM-dd", CultureInfo.InvariantCulture);
            var time = TimeSpan.Parse(request.Time, CultureInfo.InvariantCulture);
            BookingRules.Validate(date, time);

            // 2. Calcular precio y seña en el back (nunca confiar en el front)
            var court = await _courtRepository.GetById(request.CourtId)
                ?? throw new Exception("La cancha no existe.");

            var deposit = Math.Round(court.Price * court.DepositPercentage / 100m, 0);
            if (deposit <= 0)
                throw new Exception("La cancha no tiene configurado el porcentaje de seña.");

            var now = DateTime.UtcNow;
            var windowMinutes = int.Parse(_config["App:PaymentWindowMinutes"] ?? "10");
            var expiresAt = now.AddMinutes(windowMinutes);

            // 3. Crear la reserva PRIMERO: si el índice único la rechaza, el horario está tomado
            var reservation = new Reservation
            {
                Date = date,
                Time = time,
                Status = StatusEnum.PendingPayment,
                TotalPrice = court.Price,
                DepositAmount = deposit,
                PaidAmount = 0,
                ClientId = clientId,
                CourtId = court.Id,
                CreatedAt = now,
                ExpiresAt = expiresAt
            };

            try
            {
                await _reservationRepository.Create(reservation);
            }
            catch (DbUpdateException)
            {
                throw new Exception("Ese horario ya está reservado.");
            }

            // 4. Crear la preferencia de pago
            try
            {
                var frontendUrl = _config["App:FrontendUrl"];
                var webhookUrl = _config["App:WebhookUrl"];

                var preferenceRequest = new PreferenceRequest
                {
                    Items = new List<PreferenceItemRequest>
            {
                new PreferenceItemRequest
                {
                    Title = $"Seña cancha {court.Name} - {date:dd'/'MM} {time:hh\\:mm} hs",
                    Quantity = 1,
                    UnitPrice = deposit,
                    CurrencyId = "ARS"
                }
            },
                    ExternalReference = reservation.Id.ToString(), // así el webhook encuentra la reserva
                    NotificationUrl = string.IsNullOrWhiteSpace(webhookUrl) ? null : webhookUrl,
                    BackUrls = new PreferenceBackUrlsRequest
                    {
                        Success = $"{frontendUrl}/pago/resultado",
                        Pending = $"{frontendUrl}/pago/resultado",
                        Failure = $"{frontendUrl}/pago/resultado"
                    },
                    // Mercado Pago no acepta auto_return con http://localhost
                    AutoReturn = frontendUrl != null && frontendUrl.StartsWith("https") ? "approved" : null,
                    Expires = true,
                    ExpirationDateFrom = now,
                    ExpirationDateTo = expiresAt
                };

                var preference = await new PreferenceClient().CreateAsync(preferenceRequest);

                reservation.PreferenceId = preference.Id;
                await _reservationRepository.Update(reservation);

                return new CheckoutResponse
                {
                    ReservationId = reservation.Id,
                    PaymentUrl = preference.InitPoint,
                    TotalPrice = reservation.TotalPrice,
                    DepositAmount = reservation.DepositAmount,
                    ExpiresAt = expiresAt
                };
            }
            catch
            {
                // Si falla Mercado Pago, liberamos el horario
                reservation.Status = StatusEnum.Cancelled;
                await _reservationRepository.Update(reservation);
                throw new Exception("No se pudo generar el link de pago. Intentá de nuevo.");
            }
        }
    }
}
