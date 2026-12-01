using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Models.Request
{
    public class CheckoutResponse
    {
        public int ReservationId { get; set; }
        public string PaymentUrl { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal DepositAmount { get; set; }
        public DateTime ExpiresAt { get; set; } // UTC
    }
}
