using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Constants
{
    public enum StatusEnum
    {
        PendingPayment = 0, // esperando el pago de la seña
        Confirmed = 1,      // seña pagada
        Cancelled = 2,
        Expired = 3         // no se pagó a tiempo
    }
}
