using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EventEase.Data;
using EventEase.Models;

namespace EventEase.Controllers
{
    public class BookingsController : Controller
    {
        private readonly EventEaseContext _context;

        public BookingsController(EventEaseContext context)
        {
            _context = context;
        }

        // GET: Bookings
        public async Task<IActionResult> Index(string? searchQuery, string? selectedCategory, 
            DateTime? startDate, DateTime? endDate)
        {
            //Preserve Filter values for the view
            ViewData["SearchQuery"] = searchQuery;
            ViewData["SelectedCategory"] = selectedCategory;
            ViewData["StartDate"] = startDate?.ToString("yyyy-MM-dd");
            ViewData["EndDate"] = endDate?.ToString("yyyy-MM-dd");

            //Build category dropdown from EventType enum
            ViewBag.CategoryList = new SelectList(
                Enum.GetValues(typeof(EventType))
                .Cast<EventType>()
                .Select(x => new { Value = x.ToString(), Text = x.ToString() }),
                "Value",
                "Text",
                selectedCategory);

            //Start with base query

            var bookings = _context.Booking
                .Include(b => b.Event)
                .Include(b => b.Venue)
                .AsQueryable();
            //Filter by event Name or Venue Description
            if (!string.IsNullOrWhiteSpace(searchQuery))
            {
                var term = searchQuery.Trim();
                bookings = bookings.Where(b =>
                    b.Event!= null && b.Event.Event_Name.Contains(term) ||
                    b.Venue!= null && b.Venue.Venue_Description.Contains(term));
            }
            //Filter by EventType category
            if (!string.IsNullOrWhiteSpace(selectedCategory) &&
                Enum.TryParse<EventType>(selectedCategory, out var categoryValue))
            {
                bookings = bookings.Where(b =>
                b.Event != null &&
                b.Event.EventType == categoryValue);
            }
            //filter by start Date
            if (startDate.HasValue)
            {
                bookings = bookings.Where(b => b.Booking_Date.Date >= startDate.Value.Date);
            }

            //Filter by End Date
            if (endDate.HasValue)
            {
                bookings = bookings.Where(b => b.Booking_Date.Date <= endDate.Value.Date);
            }

            return View(await bookings.ToListAsync());
        }

        // GET: Bookings/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var booking = await _context.Booking
                .Include(b => b.Event)
                .Include(b => b.Venue)
                .FirstOrDefaultAsync(m => m.Booking_Id == id);
            if (booking == null)
            {
                return NotFound();
            }

            return View(booking);
        }

        // GET: Bookings/Create
        public IActionResult Create()
        {
            ViewData["Event_Id"] = new SelectList(_context.Event, "Event_Id", "Event_Name");
            ViewData["Venue_Id"] = new SelectList(_context.Venue, "Venue_Id", "Venue_Name");
            return View();
        }

        // POST: Bookings/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Booking_Id,Booking_Date,Price,Event_Id,Venue_Id")] Booking booking)
        {
            // 1. Prevent double booking
            if (HasDoubleBooking(booking.Venue_Id, booking.Booking_Date))
            {
                ModelState.AddModelError("",
                    "This venue is already reserved on this date. " +
                    "Please choose a different date or venue.");
            }

            // 2. If no errors, save
            if (ModelState.IsValid)
            {
                _context.Add(booking);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Booking created successfully.";
                return RedirectToAction(nameof(Index));
            }

            ViewData["Event_Id"] = new SelectList(_context.Event, "Event_Id", "Event_Name", booking.Event_Id);
            ViewData["Venue_Id"] = new SelectList(_context.Venue, "Venue_Id", "Venue_Name", booking.Venue_Id);
            return View(booking);
        }

        // GET: Bookings/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var booking = await _context.Booking.FindAsync(id);
            if (booking == null)
            {
                return NotFound();
            }
            ViewData["Event_Id"] = new SelectList(_context.Event, "Event_Id", "Event_Name", booking.Event_Id);
            ViewData["Venue_Id"] = new SelectList(_context.Venue, "Venue_Id", "Venue_Name", booking.Venue_Id);
            return View(booking);
        }

        // POST: Bookings/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Booking_Id,Booking_Date,Price,Event_Id,Venue_Id")] Booking booking)
        {
            if (id != booking.Booking_Id)
            {
                return NotFound();
            }

            // Prevent double booking (exclude current booking)
            if (HasDoubleBooking(booking.Venue_Id, booking.Booking_Date, booking.Booking_Id))
            {
                ModelState.AddModelError("",
                    "This venue is already reserved by another booking on this date. " +
                    "Please choose a different date or venue.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(booking);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Booking updated successfully.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BookingExists(booking.Booking_Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }

            ViewData["Event_Id"] = new SelectList(_context.Event, "Event_Id", "Event_Name", booking.Event_Id);
            ViewData["Venue_Id"] = new SelectList(_context.Venue, "Venue_Id", "Venue_Name", booking.Venue_Id);
            return View(booking);
        }

        // GET: Bookings/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var booking = await _context.Booking
                .Include(b => b.Event)
                .Include(b => b.Venue)
                .FirstOrDefaultAsync(m => m.Booking_Id == id);
            if (booking == null)
            {
                return NotFound();
            }

            return View(booking);
        }

        // POST: Bookings/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var booking = await _context.Booking.FindAsync(id);
            if (booking != null)
            {
                _context.Booking.Remove(booking);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Booking deleted successfully.";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool HasDoubleBooking(int venueId, DateTime bookingDate, int? excludeBookingId = null)
        {
            return _context.Booking.Any(b =>
                b.Venue_Id == venueId &&
                (excludeBookingId == null || b.Booking_Id != excludeBookingId) &&
                b.Booking_Date.Date == bookingDate.Date);
        }

        private bool BookingExists(int id)
        {
            return _context.Booking.Any(e => e.Booking_Id == id);
        }
    }
}