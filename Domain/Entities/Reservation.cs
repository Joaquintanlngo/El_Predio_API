using Domain.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Reservation
    {
        public int Id { get; set; }
        public DateOnly Date { get; set; }
        public TimeSpan Time { get; set; }
        public StatusEnum Status { get; set; }
        public decimal TotalPrice { get; set; }      // precio de la cancha al momento de reservar
        public decimal DepositAmount { get; set; }   // seña a pagar
        public decimal PaidAmount { get; set; }      // lo que efectivamente se pagó
        public DateTime CreatedAt { get; set; }
        public DateTime? ExpiresAt { get; set; }     // hasta cuándo se espera el pago
        public string? PreferenceId { get; set; }
        public long? MpPaymentId { get; set; }       // id del pago en Mercado Pago
        public DateTime? CancelledAt { get; set; }        // cuándo se canceló (UTC)
        public bool RefundReviewRequired { get; set; }    // canceló con 24 hs o más: el dueño revisa si devuelve la seña
        public bool HiddenByClient { get; set; }          // el cliente la ocultó de su historial
        public DateTime? RefundResolvedAt { get; set; }  // cuándo el dueño resolvió la revisión
        public bool? RefundGranted { get; set; }         // true: devolvió la seña / false: no correspondía / null: sin resolver
        public int ClientId { get; set; }
        public int CourtId { get; set; }
        public Client Client { get; set; }
        public Court Court { get; set; }
    }


}
