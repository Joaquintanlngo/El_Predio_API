using Application.Models.Request;
using Application.Models.Responses;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IReservationService
    {
        Task<List<ReservationDto>> GetAllReservation();
        Task<Reservation> GetReservationByCourtDayTime(int courtId, DateOnly date, TimeSpan time);
        Task<List<ReservationDto>> GetAllReservationForToDay();
        Task<List<ReservationDto>> GetAllReservationForDay(DateOnly date);
        Task<List<ReservationDto>> GetAllReservationForCourt(string courtName);
        Task<List<GetReservationDto>> GetAllReservationForCourtOfDay(int courtId, string date);
        Task<List<MyReservationsDto>> GetMyReservation(int userId, string status);
        Task<Reservation> CreateReservation(ReservationRequest request);
        Task<Reservation> DeleteReservation(int reservationId);
        Task<CancellationInfoDto> GetCancellationPreview(int reservationId, int userId);
        Task<CancellationInfoDto> CancelReservation(int reservationId, int userId);
        Task HideReservation(int reservationId, int userId);
        Task<List<ReservationDto>> GetPendingRefundReviews();
        Task ResolveRefundReview(int reservationId, bool granted);
        Task<AgendaDto> GetAgenda(DateOnly date);
        Task<List<ReservationDto>> Search(string query);
    }
}
