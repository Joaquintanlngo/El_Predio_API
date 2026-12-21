using Application.Interfaces;
using Application.Models.Request;
using Application.Models.Responses;
using Domain.Constants;
using Domain.Entities;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Application.Services
{
    public class ReservationService : IReservationService
    {
        private readonly IReservationRepository _reservationRepository;
        private readonly ICourtRepository _courtRepository;

        public ReservationService(IReservationRepository reservationRepository, ICourtRepository courtRepository)
        {
            _reservationRepository = reservationRepository;
            _courtRepository = courtRepository;
        }

        public async Task<List<ReservationDto>> GetAllReservation()
        {
            var reservations = await _reservationRepository.GetAllAsync();
            return reservations.Select(ReservationDto.Create).ToList();
        }

        public async Task<Reservation> GetReservationByCourtDayTime(int courtId, DateOnly date, TimeSpan time)
        {
            return await _reservationRepository.GetReservationByCourtDayTime(courtId, date, time);
        }

        public async Task<List<ReservationDto>> GetAllReservationForToDay()
        {
            var date = DateOnly.FromDateTime(DateTime.Now);
            var reservations = await _reservationRepository.GetAllReservationForToDay(date);


            if (reservations == null)
                throw new Exception("No hay reservas para ese dia");

            return reservations.Select(ReservationDto.Create).ToList();
        }

        public async Task<List<ReservationDto>> GetAllReservationForDay(DateOnly date)
        {
            var reservations = await _reservationRepository.GetAllReservationForDay(date);

            if (reservations == null) 
                throw new Exception("No hay reservas para ese dia");

            return reservations.Select(ReservationDto.Create).ToList();
        } 

        public async Task<List<ReservationDto>> GetAllReservationForCourt(string courtName)
        {
            var reservations = await _reservationRepository.GetAllReservationForCourt(courtName.ToUpper());

            if (reservations == null)
                throw new Exception("No hay reservas para ese dia");

            return reservations.Select(ReservationDto.Create).ToList();
        }
        
        public async Task<List<GetReservationDto>> GetAllReservationForCourtOfDay(int courtId, string date)
        {
            
            var reservations = await _reservationRepository.GetAllReservationForCourtOfDay(courtId, DateOnly.Parse(date));

            if (reservations == null)
                throw new Exception("No hay reservas para ese dia");

            return reservations.Select(GetReservationDto.Create).ToList();
        }

        public async Task<List<MyReservationsDto>> GetMyReservation(int userId, string status)
        {
            var reservations = await _reservationRepository.GetMyReservation(userId, status);

            return reservations.Select(r =>
            {
                var dto = MyReservationsDto.Create(r);

                dto.CanCancel = EvaluateCancellation(r).canCancel;
                dto.CanHide = CanHide(r);

                // Se puede retomar el pago si sigue pendiente y el link no venció
                dto.CanPay = r.Status == StatusEnum.PendingPayment
                    && r.ExpiresAt > DateTime.UtcNow
                    && !string.IsNullOrEmpty(r.PreferenceId);

                dto.PaymentUrl = dto.CanPay
                    ? $"https://www.mercadopago.com.ar/checkout/v1/redirect?pref_id={r.PreferenceId}"
                    : null;

                return dto;
            }).ToList();
        }

        public async Task<Reservation> CreateReservation(ReservationRequest request)
        {
            if (request == null) throw new Exception("Complete todos los campos");

            var court = await _courtRepository.GetById(request.CourtId);

            if (court == null) throw new Exception("Court not exist");

            // Parsear fecha y hora con formato fijo y validar el horario
            var date = DateOnly.ParseExact(request.Date, "yyyy-MM-dd", CultureInfo.InvariantCulture);
            var time = TimeSpan.Parse(request.Time, CultureInfo.InvariantCulture);

            BookingRules.Validate(date, time);

            var reservation = new Reservation()
            {
                Date = date,
                Time = time,
                Status = StatusEnum.PendingPayment,
                TotalPrice = court.Price,
                ClientId = request.ClientId,
                CourtId = request.CourtId,
                CreatedAt = DateTime.UtcNow,
                PreferenceId = request.PreferenceId ?? ""
            };

            return await _reservationRepository.Create(reservation);
        }

        public async Task<Reservation> DeleteReservation(int reservationId)
        {
            var reservation = await _reservationRepository.GetById(reservationId);
            if (reservation == null)
                throw new Exception("Esta reserva no existe");

            await _reservationRepository.Delete(reservation);

            return reservation;
        }




        public async Task<CancellationInfoDto> GetCancellationPreview(int reservationId, int userId)
        {
            var reservation = await GetOwnReservation(reservationId, userId);
            var (canCancel, isLate, reason) = EvaluateCancellation(reservation);

            if (!canCancel)
                return new CancellationInfoDto { CanCancel = false, Message = reason };

            string message;
            if (reservation.Status == StatusEnum.PendingPayment)
                message = "Tu reserva todavía no está pagada. Si la cancelás, el horario queda libre para otros jugadores.";
            else if (isLate)
                message = $"Faltan menos de {BookingRules.CancellationDeadlineHours} hs para tu turno. Si cancelás, perdés la seña de ${reservation.DepositAmount:N0}. El horario va a quedar libre para otros jugadores.";
            else
                message = $"Si cancelás, el horario queda libre. Después podés comunicarte con el complejo para consultar por la devolución de la seña de ${reservation.DepositAmount:N0}.";

            return new CancellationInfoDto
            {
                CanCancel = true,
                IsLate = isLate,
                RefundReviewRequired = reservation.Status == StatusEnum.Confirmed && !isLate,
                DepositAmount = reservation.DepositAmount,
                Message = message
            };
        }

        public async Task<CancellationInfoDto> CancelReservation(int reservationId, int userId)
        {
            var reservation = await GetOwnReservation(reservationId, userId);
            var (canCancel, isLate, reason) = EvaluateCancellation(reservation);

            if (!canCancel)
                throw new Exception(reason);

            var wasConfirmed = reservation.Status == StatusEnum.Confirmed;

            reservation.Status = StatusEnum.Cancelled;
            reservation.CancelledAt = DateTime.UtcNow;
            reservation.RefundReviewRequired = wasConfirmed && !isLate;
            await _reservationRepository.Update(reservation);

            string message;
            if (!wasConfirmed)
                message = "Reserva cancelada. El horario quedó libre.";
            else if (isLate)
                message = $"Reserva cancelada. La seña no se devuelve porque se canceló con menos de {BookingRules.CancellationDeadlineHours} hs de anticipación.";
            else
                message = "Reserva cancelada. Comunicate con el complejo para gestionar la devolución de la seña.";

            return new CancellationInfoDto
            {
                CanCancel = false, // ya está cancelada
                IsLate = isLate,
                RefundReviewRequired = reservation.RefundReviewRequired,
                DepositAmount = reservation.DepositAmount,
                Message = message
            };
        }

        // Busca la reserva y verifica que sea del usuario
        private async Task<Reservation> GetOwnReservation(int reservationId, int userId)
        {
            var reservation = await _reservationRepository.GetById(reservationId)
                ?? throw new Exception("La reserva no existe.");

            if (reservation.ClientId != userId)
                throw new UnauthorizedAccessException("Esta reserva no es tuya.");

            return reservation;
        }

        // La regla de negocio, en un solo lugar
        private static (bool canCancel, bool isLate, string? reason) EvaluateCancellation(Reservation reservation)
        {
            if (reservation.Status != StatusEnum.PendingPayment && reservation.Status != StatusEnum.Confirmed)
                return (false, false, "Esta reserva ya no está activa.");

            var start = reservation.Date.ToDateTime(TimeOnly.FromTimeSpan(reservation.Time));
            var timeLeft = start - DateTime.Now;

            if (timeLeft <= TimeSpan.Zero)
                return (false, false, "El turno ya empezó o pasó, no se puede cancelar.");

            var isLate = reservation.Status == StatusEnum.Confirmed
                && timeLeft < TimeSpan.FromHours(BookingRules.CancellationDeadlineHours);

            return (true, isLate, null);
        }

        public async Task HideReservation(int reservationId, int userId)
        {
            var reservation = await GetOwnReservation(reservationId, userId);

            if (!CanHide(reservation))
                throw new Exception("Solo podés ocultar reservas canceladas, no pagadas o ya jugadas.");

            reservation.HiddenByClient = true;
            await _reservationRepository.Update(reservation);
        }

        // Se puede ocultar lo que ya no está en juego
        private static bool CanHide(Reservation reservation)
        {
            if (reservation.Status == StatusEnum.Cancelled || reservation.Status == StatusEnum.Expired)
                return true;

            var start = reservation.Date.ToDateTime(TimeOnly.FromTimeSpan(reservation.Time));
            return reservation.Status == StatusEnum.Confirmed && start <= DateTime.Now; // ya jugada
        }

        public async Task<List<ReservationDto>> GetPendingRefundReviews()
        {
            var reservations = await _reservationRepository.GetPendingRefundReviews();
            return reservations.Select(ReservationDto.Create).ToList();
        }

        public async Task ResolveRefundReview(int reservationId, bool granted)
        {
            var reservation = await _reservationRepository.GetById(reservationId)
                ?? throw new Exception("La reserva no existe.");

            if (!reservation.RefundReviewRequired)
                throw new Exception("Esta reserva no tiene una devolución para revisar.");

            if (reservation.RefundResolvedAt != null)
                throw new Exception("Esta devolución ya fue resuelta.");

            reservation.RefundGranted = granted;
            reservation.RefundResolvedAt = DateTime.UtcNow;
            await _reservationRepository.Update(reservation);
        }


        public async Task<AgendaDto> GetAgenda(DateOnly date)
        {
            var courts = await _courtRepository.GetAll();
            var reservations = await _reservationRepository.GetAllForAgenda(date);

            // Ocupan un turno: señadas y pagos en curso
            var active = reservations
                .Where(r => r.Status == StatusEnum.Confirmed || r.Status == StatusEnum.PendingPayment)
                .ToList();
            var confirmed = active.Where(r => r.Status == StatusEnum.Confirmed).ToList();

            // Señas que quedaron para el dueño: canceladas que se habían pagado, tardías
            // o con la devolución ya resuelta como "no corresponde"
            var retained = reservations
                .Where(r => r.Status == StatusEnum.Cancelled
                    && r.MpPaymentId != null
                    && (!r.RefundReviewRequired || r.RefundGranted == false))
                .Sum(r => r.PaidAmount);

            return new AgendaDto
            {
                Date = date,
                Hours = Enumerable
                    .Range(BookingRules.FirstHour, BookingRules.LastHour - BookingRules.FirstHour + 1)
                    .Select(h => $"{h:00}:00")
                    .ToList(),
                Courts = courts
                    .OrderBy(c => c.Id)
                    .Select(c => new AgendaCourtDto { Id = c.Id, Name = c.Name })
                    .ToList(),
                Slots = active
                    .OrderBy(r => r.Time)
                    .Select(r => new AgendaSlotDto
                    {
                        ReservationId = r.Id,
                        CourtId = r.CourtId,
                        Court = r.Court.Name,
                        Time = r.Time.ToString(@"hh\:mm"),
                        Status = r.Status.ToString(),
                        ClientName = r.Client.FullName,
                        ClientPhone = r.Client.PhoneNumber,
                        PaidAmount = r.PaidAmount,
                        BalanceDue = r.Status == StatusEnum.Confirmed ? r.TotalPrice - r.PaidAmount : 0
                    })
                    .ToList(),
                Summary = new AgendaSummaryDto
                {
                    ConfirmedCount = confirmed.Count,
                    DepositsCollected = confirmed.Sum(r => r.PaidAmount),
                    BalanceToCollect = confirmed.Sum(r => r.TotalPrice - r.PaidAmount),
                    DepositsRetained = retained,
                    PendingPayments = active.Count - confirmed.Count
                }
            };
        }
        
        public async Task<List<ReservationDto>> Search(string query)
        {
            if (string.IsNullOrWhiteSpace(query) || query.Trim().Length < 2)
                throw new Exception("Escribí al menos 2 caracteres para buscar.");

            var reservations = await _reservationRepository.Search(query);
            return reservations.Select(ReservationDto.Create).ToList();
        }
    }
}
