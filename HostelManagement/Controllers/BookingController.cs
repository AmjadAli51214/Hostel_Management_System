using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HostelManagementSystem.Models;
using System.Threading.Tasks;
using System.Linq;
using System.Collections.Generic;

namespace HostelManagementSystem.Controllers
{
    public class BookingController : Controller
    {
        private readonly AppDbContext _context;
        public BookingController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /Booking
        public async Task<IActionResult> Index()
        {
            var bookings = await _context.Bookings
                                .Include(b => b.Student)
                                .Include(b => b.Room)
                                .ToListAsync();
            return View(bookings);
        }

        // GET: /Booking/Create
        public async Task<IActionResult> Create()
        {
            var viewModel = new BookingViewModel
            {
                Booking = new Booking(),
                Students = await _context.Students.ToListAsync(),
                Rooms = await _context.Rooms.ToListAsync()
            };
            return View(viewModel);
        }

        // POST: /Booking/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BookingViewModel model)
        {
            if (ModelState.IsValid)
            {
                _context.Bookings.Add(model.Booking);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            // reload dropdowns if validation fails
            model.Students = await _context.Students.ToListAsync();
            model.Rooms = await _context.Rooms.ToListAsync();
            return View(model);
        }

        // GET: /Booking/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null) return NotFound();

            var viewModel = new BookingViewModel
            {
                Booking = booking,
                Students = await _context.Students.ToListAsync(),
                Rooms = await _context.Rooms.ToListAsync()
            };

            return View(viewModel);
        }

        // POST: /Booking/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(BookingViewModel model)
        {
            if (ModelState.IsValid)
            {
                _context.Bookings.Update(model.Booking);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            model.Students = await _context.Students.ToListAsync();
            model.Rooms = await _context.Rooms.ToListAsync();
            return View(model);
        }

        // GET: /Booking/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var booking = await _context.Bookings
                                .Include(b => b.Student)
                                .Include(b => b.Room)
                                .FirstOrDefaultAsync(b => b.BookingID == id);

            if (booking == null) return NotFound();
            return View(booking);
        }

        // GET: /Booking/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var booking = await _context.Bookings
                                .Include(b => b.Student)
                                .Include(b => b.Room)
                                .FirstOrDefaultAsync(b => b.BookingID == id);

            if (booking == null) return NotFound();
            return View(booking);
        }

        // POST: /Booking/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking != null)
            {
                _context.Bookings.Remove(booking);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
