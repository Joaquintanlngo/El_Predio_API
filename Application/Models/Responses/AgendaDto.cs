using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Models.Responses
{
    public class AgendaDto
    {
        public DateOnly Date { get; set; }
        public List<string> Hours { get; set; } = new();          // "17:00", "18:00", ...
        public List<AgendaCourtDto> Courts { get; set; } = new();
        public List<AgendaSlotDto> Slots { get; set; } = new();   // solo turnos ocupados
        public AgendaSummaryDto Summary { get; set; } = new();
    }

    public class AgendaCourtDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class AgendaSlotDto
    {
        public int ReservationId { get; set; }
        public int CourtId { get; set; }
        public string Court { get; set; }
        public string Time { get; set; }          // "HH:mm"
        public string Status { get; set; }        // "Confirmed" o "PendingPayment"
        public string ClientName { get; set; }
        public string ClientPhone { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal BalanceDue { get; set; }   // lo que hay que cobrar en el complejo
    }

    public class AgendaSummaryDto
    {
        public int ConfirmedCount { get; set; }
        public decimal DepositsCollected { get; set; }   // señas cobradas
        public decimal BalanceToCollect { get; set; }    // a cobrar en el complejo
        public decimal DepositsRetained { get; set; }    // señas que quedaron por cancelaciones
        public int PendingPayments { get; set; }         // pagos en curso
    }
}
