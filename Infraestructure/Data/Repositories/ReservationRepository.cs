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
        public async Task<List<Reservation>> GetAllReservationForToDay(DateOnly date)
        {
            return (await _context.Reservations
                .Include(c => c.Client)
                .Include(c => c.Court)
                .Where(c => c.Date == date)
                .ToListAsync())
                .OrderBy(c => c.Time)
                .ToList();
        }
        public async Task<List<Reservation>> GetAllReservationForDay(DateOnly date)
        {
            return (await _context.Reservations
                .Include(c => c.Client)
                .Include(c => c.Court)
                .Where(c => c.Date == date)
                .ToListAsync())
                .OrderBy(c => c.Time)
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
            var currentTime = DateTime.Now.TimeOfDay;
            var currentDay = DateOnly.FromDateTime(DateTime.Now);


            var query = _context.Reservations
                .Include(c => c.Client)
                .Include(c => c.Court)
                .Where(c => c.ClientId == userId && !c.HiddenByClient)
                .AsEnumerable();

            if (status == "Activas")
            {
                query = query.Where(c =>
                    (c.Status == StatusEnum.PendingPayment || c.Status == StatusEnum.Confirmed)
                    && (c.Date > currentDay || (c.Date == currentDay && c.Time >= currentTime))
                );
            }
            else if (status == "Pasadas")
            {
                query = query.Where(c =>
                    c.Date < currentDay || (c.Date == currentDay && c.Time < currentTime)
                );
            }

            var result = query
                .OrderBy(c => c.Date)
                .ThenBy(c => c.Time)
                .ToList();

            return await Task.FromResult(result);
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
    }
}
