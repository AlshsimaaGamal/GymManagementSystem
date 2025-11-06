using GymManagementSystem.BLL.Services.Interfaces;
using GymManagementSystem.BLL.ViewModels.Booking;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagementSystem.PL.Controllers
{
    [Authorize]
    public class BookingController : Controller
    {
        private readonly IBookingService _bookingService;

        public BookingController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }
        public IActionResult Index()
        {
            var Bookings = _bookingService.GetAllSessions();
            return View(Bookings);
        }
        public ActionResult UpcomingSessionMembers(int id)
        {
            var Members = _bookingService.GetMembersForUpcomingBySessionId(id);
            return View(Members);
        }
        public ActionResult Create(int id)
        {
            var members = _bookingService.GetMembersForDropDown(id);
            ViewBag.members = new SelectList(members, "Id", "Name");
            return View();
        }
        [HttpPost]
        public ActionResult Create(CreateBookingViewModel createdBooking)
        {

            var result = _bookingService.CreateNewBooking(createdBooking);
            if (result)
            {
                TempData["SuccessMessage"] = "Booking Created successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to Create Booking.";
            }

            return RedirectToAction(nameof(UpcomingSessionMembers), new { id = createdBooking.SessionId });
        }
        [HttpPost]
        public ActionResult Cancel(int memberId, int sessionId)
        {
            var result = _bookingService.CancelBooking(memberId, sessionId);
            if (result)
            {
                TempData["SuccessMessage"] = "Booking cancelled successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to cancel Booking.";
            }

            return RedirectToAction(nameof(UpcomingSessionMembers), new { id = sessionId });
        }

        public ActionResult OngoingSessionMembers(int id)
        {
            var Members = _bookingService.GetMembersForOngoingBySessionId(id);
            return View(Members);
        }
        [HttpPost]
        public ActionResult Attended(int memberId, int sessionId)
        {
            var result = _bookingService.MemberAttended(memberId, sessionId);
            return RedirectToAction(nameof(OngoingSessionMembers), new { id = sessionId });

        }
    }
}
