using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Models.Responses
{
    public class CancellationInfoDto
    {
        public bool CanCancel { get; set; }             // si se puede cancelar
        public bool IsLate { get; set; }                // señada y faltan menos de 24 hs: pierde la seña
        public bool RefundReviewRequired { get; set; }  // señada con 24 hs o más: el dueño revisa la devolución
        public decimal DepositAmount { get; set; }
        public string Message { get; set; }             // texto listo para mostrarle al cliente
    }
}
