using Microsoft.AspNetCore.Mvc;
using HotelManagement.Data;
using HotelManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelManagement.Controllers
{
    public class BookingController : Controller
    {
        private readonly ApplicationDbContext _db;
        public BookingController(ApplicationDbContext db) { _db = db; }

        public async Task<IActionResult> Book(int roomId)
        {
            var room = await _db.Rooms.FindAsync(roomId);
            if (room == null || !room.IsAvailable) return NotFound();
            ViewData["Room"] = room;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Book(int roomId, DateTime checkIn, DateTime checkOut, int userId)
        {
            var room = await _db.Rooms.FindAsync(roomId);
            if (room == null || !room.IsAvailable) return NotFound();

            var days = (checkOut - checkIn).Days;
            if (days <= 0) { ModelState.AddModelError("", "Invalid dates"); return View(); }

            var booking = new Booking {
                RoomId = roomId, UserId = userId, CheckIn = checkIn, CheckOut = checkOut,
                TotalPrice = room.PricePerNight * days
            };
            _db.Bookings.Add(booking);
            room.IsAvailable = false;
            await _db.SaveChangesAsync();
            return RedirectToAction("Index", "Rooms");
        }
    }
}
