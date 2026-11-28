using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Court
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Duration { get; set; }
        public decimal Price { get; set; }
        public decimal DepositPercentage { get; set; } = 30;
        public string Description { get; set; }
        public bool IsAvailable { get; set; }
        public string Category { get; set; }
        public List<Reservation>? Reservations { get; set; }

    }
}
