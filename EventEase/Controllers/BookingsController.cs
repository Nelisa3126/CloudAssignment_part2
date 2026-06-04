using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EventEase.Data;
using EventEase.Models;
//=============================================================================
// CODE ATTRIBUTION — BookingsController.cs
//=============================================================================

// Usage  : [ValidateAntiForgeryToken] — CSRF protection on all POST actions
// Author : Microsoft
// Link   : https://learn.microsoft.com/en-us/aspnet/core/security/anti-request-forgery
// Date Accessed: 4 June 2026

// Usage  : [Bind] attribute — overposting/mass assignment protection on
//          Create and Edit POST actions
// Author : Microsoft
// Link   : https://learn.microsoft.com/en-us/aspnet/mvc/overview/getting-started/getting-started-with-ef-using-mvc/implementing-basic-crud-functionality-with-the-entity-framework-in-asp-net-mvc-application#overposting
// Date Accessed: 4 June 2026

// Usage  : Include() — eager loading of related Event and Venue navigation
//          properties when querying Bookings, used in Index, Details, and Delete
// Author : Microsoft
// Link   : https://learn.microsoft.com/en-us/ef/core/querying/related-data/eager
// Date Accessed: 4 June 2026

// Usage  : AsQueryable() — deferred LINQ query building; allows filters to
//          be chained conditionally before the query is sent to the database
// Author : Microsoft
// Link   : https://learn.microsoft.com/en-us/dotnet/api/system.linq.queryable
// Date Accessed: 4 June 2026

// Usage  : Enum.GetValues() + .Cast<T>() + .Select() — dynamically building
//          a dropdown list from an enum (EventType) for the category filter
// Author : Microsoft
// Link   : https://learn.microsoft.com/en-us/dotnet/api/system.enum.getvalues
// Date Accessed: 4 June 2026

// Usage  : Enum.TryParse<T>() — safely parsing the selectedCategory string
//          query parameter back into an EventType enum value for filtering
// Author : Microsoft
// Link   : https://learn.microsoft.com/en-us/dotnet/api/system.enum.tryparse
// Date Accessed: 4 June 2026

// Usage  : SelectList constructor with selected-value overload — pre-selecting
//          the current value in Event and Venue dropdowns on Edit/Create views
// Author : Microsoft
// Link   : https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.rendering.selectlist
// Date Accessed: 4 June 2026

// Usage  : DbUpdateConcurrencyException — handling optimistic concurrency
//          conflicts in the Edit POST action; checks entity existence before
//          deciding whether to return NotFound or re-throw
// Author : Microsoft
// Link   : https://learn.microsoft.com/en-us/ef/core/saving/concurrency
// Date Accessed: 4 June 2026

// Usage  : DateTime.Date property — stripping the time component when
//          comparing booking dates, used in both date-range filters and
//          the double-booking guard
// Author : Microsoft
// Link   : https://learn.microsoft.com/en-us/dotnet/api/system.datetime.date
// Date Accessed: 4 June 2026

// Usage  : HasDoubleBooking() — custom double-booking prevention helper;
//          uses an optional excludeBookingId parameter to allow a booking
//          to be edited without conflicting with itself
// Concept: Unique constraint enforcement at application layer via LINQ .Any()
// Author : Stack Overflow
// Link   : https://stackoverflow.com/q/3855772
// Date Accessed: 4 June 2026

// Usage  : Nullable DateTime? parameters with .HasValue / .Value pattern —
//          optional date range filter parameters in the Index action
// Author : Microsoft
// Link   : https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/nullable-value-types
// Date Accessed: 4 June 2026

//=============================================================================
// AI USE DECLARATION — BookingsController.cs
//=============================================================================

// Portions of this controller were developed with the assistance of
// Claude (Anthropic), an AI assistant.
//
// AI was used to assist with:
//   - Chained conditional LINQ filtering pattern using AsQueryable()
//   - Double-booking prevention logic in HasDoubleBooking(), including
//     the optional excludeBookingId parameter to handle edit scenarios
//   - Enum-to-SelectList conversion for the category dropdown
//   - DateTime.Date comparison pattern for date-range filtering
//
// The following link leads to a conversation log relevant to this content:
// Link: https://claude.ai/chat/d8fd111c-e38c-4a00-bb19-7a3a9ecc31d2
//       
//
// Note: All AI-generated suggestions were reviewed, tested, and adapted
// by the me before inclusion in this codebase.

//=============================================================================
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