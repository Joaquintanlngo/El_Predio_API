using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Models.Request
{
    public class CheckoutRequest
    {
        public int CourtId { get; set; }
        public string Date { get; set; } // "yyyy-MM-dd"
        public string Time { get; set; } // "HH:mm"
    }
}
