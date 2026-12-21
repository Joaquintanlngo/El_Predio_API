using Application.Interfaces;
using Domain.Constants;
using Domain.Interfaces;
using MercadoPago.Client.MerchantOrder;
using MercadoPago.Client.Payment;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Infrastructure.Services
{
    public class WebhookService : IWebhookService
    {
        private readonly IConfiguration _config;
        private readonly IReservationRepository _reservationRepository;
        private readonly ILogger<WebhookService> _logger;

        public WebhookService(IConfiguration config, IReservationRepository reservationRepository, ILogger<WebhookService> logger)
        {
            _config = config;
            _reservationRepository = reservationRepository;
            _logger = logger;
        }

        public async Task HandlePaymentNotificationAsync(string json, Dictionary<string, string> queryParams, Dictionary<string, string> headers)
        {
            // 1. Tipo de notificación e id (vienen en la query o en el body)
            var type = queryParams.GetValueOrDefault("type") ?? queryParams.GetValueOrDefault("topic");
            var dataId = queryParams.GetValueOrDefault("data.id") ?? queryParams.GetValueOrDefault("id");

            if (string.IsNullOrEmpty(type) || string.IsNullOrEmpty(dataId))
            {
                try
                {
                    using var doc = JsonDocument.Parse(json);
                    var root = doc.RootElement;
                    if (type == null && root.TryGetProperty("type", out var t)) type = t.GetString();
                    if (dataId == null && root.TryGetProperty("data", out var d) && d.TryGetProperty("id", out var i))
                        dataId = i.ValueKind == JsonValueKind.Number ? i.GetRawText() : i.GetString();
                }
                catch (JsonException)
                {
                    _logger.LogWarning("Webhook con body inválido, se ignora.");
                    return;
                }
            }

            // 2a. Notificación de pago: procesamos ese pago
            if (type == "payment")
            {
                if (!long.TryParse(dataId, out var paymentId))
                {
                    _logger.LogWarning("Webhook de pago sin id válido: {DataId}", dataId);
                    return;
                }

                if (!IsValidSignature(headers, queryParams.GetValueOrDefault("data.id") ?? dataId))
                    throw new UnauthorizedAccessException("Firma de webhook inválida.");

                await ProcessPaymentAsync(paymentId);
                return;
            }

            // 2b. Notificación de orden: trae la lista de pagos, procesamos cada uno
            if (type == "merchant_order")
            {
                if (!long.TryParse(dataId, out var orderId))
                {
                    _logger.LogWarning("Webhook de orden sin id válido: {DataId}", dataId);
                    return;
                }

                var order = await new MerchantOrderClient().GetAsync(orderId);
                _logger.LogInformation("Orden {OrderId} con {Count} pago(s).", orderId, order.Payments?.Count ?? 0);

                if (order.Payments != null)
                {
                    foreach (var p in order.Payments)
                    {
                        if (p.Id.HasValue)
                            await ProcessPaymentAsync(p.Id.Value);
                    }
                }
                return;
            }

            _logger.LogInformation("Webhook de tipo {Type} ignorado.", type);
        }

        private async Task ProcessPaymentAsync(long paymentId)
        {
            // Consultar el pago real a Mercado Pago (fuente de verdad)
            var payment = await new PaymentClient().GetAsync(paymentId);
            _logger.LogInformation("Pago {PaymentId}: estado {Status}, monto {Amount}, referencia {Ref}",
                payment.Id, payment.Status, payment.TransactionAmount, payment.ExternalReference);

            // Buscar la reserva por ExternalReference
            if (!int.TryParse(payment.ExternalReference, out var reservationId))
            {
                _logger.LogWarning("Pago {PaymentId} sin ExternalReference válida.", payment.Id);
                return;
            }

            var reservation = await _reservationRepository.GetById(reservationId);
            if (reservation == null)
            {
                _logger.LogWarning("No existe la reserva {ReservationId} del pago {PaymentId}.", reservationId, payment.Id);
                return;
            }

            // Idempotencia: este pago ya se aplicó a esta reserva,
            // aunque después el cliente la haya cancelado
            if (reservation.MpPaymentId == payment.Id)
            {
                _logger.LogInformation("Pago {PaymentId} ya procesado.", payment.Id);
                return;
            }

            // Pendiente o rechazado: no hacemos nada, la reserva vence sola
            if (payment.Status != "approved")
                return;

            // Validar monto
            var paid = payment.TransactionAmount ?? 0;
            if (paid < reservation.DepositAmount)
            {
                await RefundAsync(payment.Id!.Value, $"monto {paid} menor a la seña {reservation.DepositAmount}");
                return;
            }

            // Decidir según el estado de la reserva
            if (reservation.Status == StatusEnum.PendingPayment || reservation.Status == StatusEnum.Expired)
            {
                // Si venció, verificar que nadie haya tomado el horario
                if (reservation.Status == StatusEnum.Expired)
                {
                    var other = await _reservationRepository.GetReservationByCourtDayTime(
                        reservation.CourtId, reservation.Date, reservation.Time);

                    if (other != null && other.Id != reservation.Id)
                    {
                        await RefundAsync(payment.Id!.Value, "pagó tarde y el horario ya fue tomado");
                        return;
                    }
                }

                reservation.Status = StatusEnum.Confirmed;
                reservation.PaidAmount = paid;
                reservation.MpPaymentId = payment.Id;

                try
                {
                    await _reservationRepository.Update(reservation);
                    _logger.LogInformation("Reserva {ReservationId} confirmada con el pago {PaymentId}.", reservation.Id, payment.Id);
                }
                catch (DbUpdateException)
                {
                    // El índice único la rechazó: otra reserva tomó el horario justo ahora
                    await RefundAsync(payment.Id!.Value, "el horario fue tomado mientras se confirmaba");
                }
                return;
            }

            // Cancelada sin haberse pagado nunca: devolver la plata
            await RefundAsync(payment.Id!.Value, $"la reserva {reservation.Id} está en estado {reservation.Status}");
        }

        private async Task RefundAsync(long paymentId, string reason)
        {
            _logger.LogWarning("Reembolsando pago {PaymentId}: {Reason}", paymentId, reason);
            try
            {
                await new PaymentRefundClient().RefundAsync(paymentId);
            }
            catch (Exception ex)
            {
                // Si el reembolso falla hay que hacerlo a mano desde el panel de Mercado Pago
                _logger.LogError(ex, "No se pudo reembolsar el pago {PaymentId}.", paymentId);
            }
        }

        private bool IsValidSignature(Dictionary<string, string> headers, string dataId)
        {
            var secret = _config["MercadoPago:WebhookSecret"];
            if (string.IsNullOrWhiteSpace(secret))
            {
                _logger.LogWarning("WebhookSecret no configurado: se omite la validación de firma.");
                return true;
            }

            var signature = headers.GetValueOrDefault("x-signature");
            if (string.IsNullOrEmpty(signature))
            {
                // El pago igual se verifica contra la API de Mercado Pago
                _logger.LogWarning("Notificación sin x-signature.");
                return true;
            }

            string? ts = null, v1 = null;
            foreach (var part in signature.Split(','))
            {
                var kv = part.Split('=', 2);
                if (kv.Length != 2) continue;
                if (kv[0].Trim() == "ts") ts = kv[1].Trim();
                if (kv[0].Trim() == "v1") v1 = kv[1].Trim();
            }

            if (ts == null || v1 == null) return false;

            var requestId = headers.GetValueOrDefault("x-request-id");
            var manifest = $"id:{dataId.ToLowerInvariant()};request-id:{requestId};ts:{ts};";

            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
            var hash = Convert.ToHexString(hmac.ComputeHash(Encoding.UTF8.GetBytes(manifest))).ToLowerInvariant();

            return CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(hash), Encoding.UTF8.GetBytes(v1));
        }
    }
}