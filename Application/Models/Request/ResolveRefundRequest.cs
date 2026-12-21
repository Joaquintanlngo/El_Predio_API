using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Models.Request
{
    public class ResolveRefundRequest
    {
        public bool Granted { get; set; } // true: se devolvió la seña / false: no correspondía
    }
}
