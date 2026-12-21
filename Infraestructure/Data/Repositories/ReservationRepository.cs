using Application.Models.Responses;
using Domain.Constants;
using Domain.Entities;
using Domain.Interfaces;
using Infraestructure.Data;
using Infraestructure.Data.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Infrastructure.Data.Repositories
{
    public class ReservationRepository : BaseRepository<Reservation>, IReservationRepository
    {
        private readonly ApplicationContext _context;

        public ReservationRepository(ApplicationContext context) : base(context)
        {
            _context = context;
        }


        private static readonly Expression<Func<Reservation, bool>> RelevantForOwner = r =>
    r.Status == StatusEnum.Confirmed
    || (r.Status == StatusEnum.Cancelled && r.MpPaymentId != null);
        public async Task<List<Reservation>> GetAllAsync()
        {
            return await _context.Reservations
                .Include(c => c.Client)
                .Include(c => c.Court)
                .Where(c => c.Date >= DateOnly.FromDateTime(DateTime.Today))
                .OrderBy(c => c.Date)
                .ToListAsync();
        }

        public async Task<Reservation> GetByPreferenceId(string preferenceId)
        {
            return await _context.Reservations
                .FirstOrDefaultAsync(r => r.PreferenceId == preferenceId);
        }
        public Task<List<Reservation>> GetAllReservationForToDay(DateOnly date)
    => GetAllReservationForDay(date);
        public async Task<List<Reservation>> GetAllReservationForDay(DateOnly date)
        {
            return (await _context.Reservations
                .Include(c => c.Client)
                .Include(c => c.Court)
                .Where(c => c.Date == date)
                .Where(RelevantForOwner)
                .ToListAsync())
                .OrderBy(c => c.Time)
                .ThenBy(c => c.Status) // en el mismo horario, la señada antes que la cancelada
                .ToList();
        }
        public async Task<List<Reservation>> GetAllReservationForCourt(string courtName)
        {
            return await _context.Reservations
                .Include(c => c.Client)
                .Include(c => c.Court)
                .Where(c => c.Court.Name == courtName)
                .Where(c => c.Date >= DateOnly.FromDateTime(DateTime.Today))
                .OrderBy(c => c.Date)
                .ToListAsync();
        }
        
        public async Task<List<Reservation>> GetAllReservationForCourtOfDay(int courtId, DateOnly date)
        {
            return await _context.Reservations
                .Include(c => c.Client)
                .Include(c => c.Court)
                .Where(c => c.Court.Id == courtId && c.Date == date)
                .ToListAsync();
        }


        public async Task<Reservation> GetReservationByCourtDayTime(int courtId, DateOnly date, TimeSpan time)
        {
            return await _context.Reservations
                .Include(c => c.Client)
                .Include(c => c.Court)
                .FirstOrDefaultAsync(c => c.CourtId == courtId
                    && c.Date == date
                    && c.Time == time
                    && (c.Status == StatusEnum.PendingPayment || c.Status == StatusEnum.Confirmed));
        }
        public async Task<List<Reservation>> GetMyReservation(int userId, string status)
        {
            var now = DateTime.Now;
            var today = DateOnly.FromDateTime(now);
            var currentTime = now.TimeOfDay;

            var reservations = await _context.Reservations
                .Include(r => r.Court)
                .Where(r => r.ClientId == userId && !r.HiddenByClient)
                .ToListAsync();

            bool IsFuture(Reservation r) => r.Date > today || (r.Date == today && r.Time >= currentTime);

            return status switch
            {
                // Pendientes y señadas que todavía no se jugaron, la más cercana primero
                "Proximas" => reservations
                    .Where(r => (r.Status == StatusEnum.PendingPayment || r.Status == StatusEnum.Confirmed) && IsFuture(r))
                    .OrderBy(r => r.Date).ThenBy(r => r.Time)
                    .ToList(),

                // Señadas que ya pasaron, la más reciente primero
                "Jugadas" => reservations
                    .Where(r => r.Status == StatusEnum.Confirmed && !IsFuture(r))
                    .OrderByDescending(r => r.Date).ThenByDescending(r => r.Time)
                    .ToList(),

                // Canceladas y no pagadas, la más reciente primero
                "Canceladas" => reservations
                    .Where(r => r.Status == StatusEnum.Cancelled || r.Status == StatusEnum.Expired)
                    .OrderByDescending(r => r.Date).ThenByDescending(r => r.Time)
                    .ToList(),

                _ => reservations
                    .OrderByDescending(r => r.Date).ThenByDescending(r => r.Time)
                    .ToList()
            };
        }

        public async Task ExpirePendingReservations()
        {
            // Margen de 5 min después del vencimiento por si el webhook llega tarde
            var limit = DateTime.UtcNow.AddMinutes(-5);

            await _context.Reservations
                .Where(r => r.Status == StatusEnum.PendingPayment
                    && (r.ExpiresAt < limit || (r.ExpiresAt == null && r.CreatedAt < limit)))
                .ExecuteUpdateAsync(s => s.SetProperty(r => r.Status, StatusEnum.Expired));
        }

        public async Task<List<Reservation>> GetPendingRefundReviews()
        {
            return await _context.Reservations
                .Include(r => r.Client)
                .Include(r => r.Court)
                .Where(r => r.RefundReviewRequired && r.RefundResolvedAt == null)
                .OrderBy(r => r.CancelledAt) // la más vieja primero: es la que lleva más tiempo esperando
                .ToListAsync();
        }

        // Todas las reservas del día, de cualquier estado: el servicio decide qué mostrar
        public async Task<List<Reservation>> GetAllForAgenda(DateOnly date)
        {
            return await _context.Reservations
                .Include(r => r.Client)
                .Include(r => r.Court)
                .Where(r => r.Date == date)
                .ToListAsync();
        }

        public async Task<List<Reservation>> Search(string query)
        {
            var q = query.Trim().ToLower();
            int.TryParse(q, out var reservationId);
            long.TryParse(q, out var paymentId);

            var results = await _context.Reservations
                .Include(r => r.Client)
                .Include(r => r.Court)
                .Where(r =>
                    r.Client.FullName.ToLower().Contains(q)
                    || r.Client.Email.ToLower().Contains(q)
                    || r.Client.PhoneNumber.Contains(q)
                    || (reservationId > 0 && r.Id == reservationId)
                    || (paymentId > 0 && r.MpPaymentId == paymentId))
                .ToListAsync();

            // Más recientes primero; el orden por hora se hace en memoria por SQLite
            return results
                .OrderByDescending(r => r.Date)
                .ThenByDescending(r => r.Time)
                .Take(100)
                .ToList();
        }
    }
}
