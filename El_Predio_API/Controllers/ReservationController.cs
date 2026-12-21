using Application.Interfaces;
using Application.Models.Request;
using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using Web.Extensions;

namespace Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ReservationController : ControllerBase
    {
        private readonly IReservationService _reservationService;

        public ReservationController(IReservationService reservationService)
        {
            _reservationService = reservationService;
        }

        [HttpGet("[action]")]
        [Authorize(Roles = "SysAdmin")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                return Ok(await _reservationService.GetAllReservation());
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("[action]")]
        [Authorize(Roles = "SysAdmin")]
        public async Task<IActionResult> GetReservationByCourtDayTime(int courtId, string date, string time)
        {
            try
            {
                var reservation = await _reservationService.GetReservationByCourtDayTime(courtId, DateOnly.Parse(date), TimeSpan.Parse(time));
                return Ok(reservation.Id);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("[action]/Filter-For-Today")]
        [Authorize(Roles = "SysAdmin")]
        public async Task<IActionResult> GetAllReservationDay()
        {
            try
            {
                return Ok(await _reservationService.GetAllReservationForToDay());
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("[action]/Filter-For-Day")]
        [Authorize(Roles = "SysAdmin")]
        public async Task<IActionResult> GetAllReservation(string date)
        {
            try
            {
                return Ok(await _reservationService.GetAllReservationForDay(DateOnly.Parse(date)));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("[action]")]
        [Authorize(Roles = "SysAdmin")]
        public async Task<IActionResult> GetAllReservationForCourt(string courtName)
        {
            try
            {
                return Ok(await _reservationService.GetAllReservationForCourt(courtName));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("[action]/Filter-For-Court-Of-Today")]
        [Authorize(Roles = "SysAdmin")]
        public async Task<IActionResult> GetAllReservationForCourtOfDay(int courtId, string date)
        {
            try
            {
                return Ok(await _reservationService.GetAllReservationForCourtOfDay(courtId, date));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> GetMyReservation(string status)
        {
            try
            {
                return Ok(await _reservationService.GetMyReservation(User.GetUserIntId(), status));
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }

        [HttpPost("[action]")]
        [Authorize(Roles = "SysAdmin")]
        public async Task<IActionResult> Create(ReservationRequest request)
        {
            try
            {
                return Ok(await _reservationService.CreateReservation(request));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("[action]")]
        [Authorize(Roles = "SysAdmin")]
        public async Task<IActionResult> Delete(int reservationId)
        {
            try
            {
                return Ok(await _reservationService.DeleteReservation(reservationId));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }



        [HttpGet("{id:int}/CancelPreview")]
        public async Task<IActionResult> CancelPreview(int id)
        {
            try
            {
                return Ok(await _reservationService.GetCancellationPreview(id, User.GetUserIntId()));
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("{id:int}/Cancel")]
        public async Task<IActionResult> Cancel(int id)
        {
            try
            {
                return Ok(await _reservationService.CancelReservation(id, User.GetUserIntId()));
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("{id:int}/Hide")]
        public async Task<IActionResult> Hide(int id)
        {
            try
            {
                await _reservationService.HideReservation(id, User.GetUserIntId());
                return Ok();
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("[action]")]
        [Authorize(Roles = "SysAdmin")]
        public async Task<IActionResult> PendingRefunds()
        {
            try
            {
                return Ok(await _reservationService.GetPendingRefundReviews());
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("{id:int}/ResolveRefund")]
        [Authorize(Roles = "SysAdmin")]
        public async Task<IActionResult> ResolveRefund(int id, [FromBody] ResolveRefundRequest request)
        {
            try
            {
                await _reservationService.ResolveRefundReview(id, request.Granted);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }


        [HttpGet("[action]")]
        [Authorize(Roles = "SysAdmin")]
        public async Task<IActionResult> Agenda(string? date)
        {
            try
            {
                var day = string.IsNullOrEmpty(date)
                    ? DateOnly.FromDateTime(DateTime.Now)
                    : DateOnly.ParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture);

                return Ok(await _reservationService.GetAgenda(day));
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("[action]")]
        [Authorize(Roles = "SysAdmin")]
        public async Task<IActionResult> Search(string q)
        {
            try
            {
                return Ok(await _reservationService.Search(q));
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
