using Domain.Constants;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Models.Responses
{
    public class ReservationDto
    {
        public int Id { get; set; }
        public DateOnly Date { get; set; }
        public TimeSpan Time { get; set; }
        public string Status { get; set; }
        public int ClientId { get; set; }
        public int CourtId { get; set; }
        public string Court { get; set; }
        public string ClientName { get; set; }
        public string ClientPhone { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal DepositAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public DateTime? CancelledAt { get; set; }
        public bool RefundReviewRequired { get; set; }
        public DateTime? RefundResolvedAt { get; set; }
        public bool? RefundGranted { get; set; }
        public long? MpPaymentId { get; set; }


        public static ReservationDto Create(Reservation reservation)
        {
            if (reservation == null)
                throw new Exception("Not reservation");
                return new ReservationDto
            {
                Id = reservation.Id,
                Date = reservation.Date,
                Time = reservation.Time,
                Status = reservation.Status.ToString(),
                ClientId = reservation.ClientId,
                CourtId = reservation.CourtId,
                Court = reservation.Court.Name,
                ClientName = reservation.Client.FullName,
                ClientPhone = reservation.Client.PhoneNumber,
                TotalPrice = reservation.TotalPrice,
                DepositAmount = reservation.DepositAmount,
                PaidAmount = reservation.PaidAmount,
                CancelledAt = reservation.CancelledAt,
                RefundReviewRequired = reservation.RefundReviewRequired,
                RefundResolvedAt = reservation.RefundResolvedAt,
                RefundGranted = reservation.RefundGranted,
                MpPaymentId = reservation.MpPaymentId
                };
        }
    }
}
