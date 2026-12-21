using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Constants
{
    public static class BookingRules
    {
        public const int FirstHour = 17; // primer turno
        public const int LastHour = 22;  // último turno
        public const int CancellationDeadlineHours = 24; // límite para cancelar sin perder la seña
        public static void Validate(DateOnly date, TimeSpan time)
        {
            if (time.Minutes != 0 || time.Seconds != 0)
                throw new Exception("Los turnos empiezan en hora en punto.");

            if (time.Hours < FirstHour || time.Hours > LastHour)
                throw new Exception($"Solo se puede reservar entre las {FirstHour}:00 y las {LastHour}:00.");

            var start = date.ToDateTime(TimeOnly.FromTimeSpan(time));
            if (start <= DateTime.Now)
                throw new Exception("No se puede reservar un turno que ya pasó.");
        }
    }
}
