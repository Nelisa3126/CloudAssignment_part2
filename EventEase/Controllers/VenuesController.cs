using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EventEase.Data;
using EventEase.Models;
using EventEase.Services;
//Code Attribution

//Usage: Global exception handling logic
//Author: Vandermerwe
//Link: https://stackoverflow.com/q/17046351
//Date Accessed: 7 May 2026
//Date Published: 2013
//Version: ASP.NET MVC 4 

//Usage: Filtering list logic in ASP.NET Core MVC
//Author: Stack Overflow
//Link: https://stackoverflow.com/q/79930339
//Date Accessed: 7 May 2026
//Date Published: 2025
//Version: ASP.NET Core 8.0 / 9.0

//=============================================================================
// CODE ATTRIBUTION — VenuesController.cs
//=============================================================================

// Usage  : Overposting / bind attribute protection on POST actions
// Concept: Using [Bind] to whitelist model properties and prevent mass assignment
// Author : Microsoft
// Link   : https://learn.microsoft.com/en-us/aspnet/mvc/overview/getting-started/getting-started-with-ef-using-mvc/implementing-basic-crud-functionality-with-the-entity-framework-in-asp-net-mvc-application#overposting
// Date Accessed: 7 May 2026

// Usage  : [ValidateAntiForgeryToken] — CSRF protection on POST actions
// Author : Microsoft
// Link   : https://learn.microsoft.com/en-us/aspnet/core/security/anti-request-forgery
// Date Accessed: 7 May 2026

// Usage  : AsNoTracking() — reading an entity without attaching it to the
//          change tracker, used here to preserve the existing Venue_Url
//          when no new image is uploaded during an edit
// Author : Microsoft
// Link   : https://learn.microsoft.com/en-us/ef/core/querying/tracking#no-tracking-queries
// Date Accessed: 7 May 2026

// Usage  : DbUpdateConcurrencyException — handling optimistic concurrency
//          conflicts when two users edit the same record simultaneously
// Author : Microsoft
// Link   : https://learn.microsoft.com/en-us/ef/core/saving/concurrency
// Date Accessed: 7 May 2026

// Usage  : Include() — eager loading of related navigation properties
//          (Bookings) when loading a Venue for deletion
// Author : Microsoft
// Link   : https://learn.microsoft.com/en-us/ef/core/querying/related-data/eager
// Date Accessed: 7 May 2026

// Usage  : ModelState.Remove() — selectively clearing a model state key
//          so validation does not fail on a field not submitted in a form
// Author : Stack Overflow
// Link   : https://stackoverflow.com/q/6280506
// Date Accessed: 7 May 2026

// Usage  : Blob Storage upload/delete pattern with Azure Blob Service
//          (custom BlobService wrapper around Azure.Storage.Blobs SDK)
// Author : Microsoft
// Link   : https://learn.microsoft.com/en-us/azure/storage/blobs/storage-blob-dotnet-get-started
// Date Accessed: 7 May 2026

//=============================================================================

namespace EventEase.Controllers
{
    public class VenuesController : Controller
    {
        private readonly EventEaseContext _context;
        private readonly BlobService _blobService;

        public VenuesController(EventEaseContext context, BlobService blobService)
        {
            _context = context;
            _blobService = blobService;
        }

        // GET: Venues
        public async Task<IActionResult> Index()
        {
            return View(await _context.Venue.ToListAsync());
        }

        // GET: Venues/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var venue = await _context.Venue
                .FirstOrDefaultAsync(m => m.Venue_Id == id);
            if (venue == null)
            {
                return NotFound();
            }

            return View(venue);
        }

        // GET: Venues/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Venues/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Venue_Id,Venue_Name,Venue_Description,Capacity,Location,Venue_Url")] Venue venue)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if(venue.VenueImageFile != null && venue.VenueImageFile.Length > 0)
                    {
                        //uPLOAD IMAGE TO aZURITE AND STORE THE RETURENED BLOB url
                        venue.Venue_Url = await _blobService.UploadImageAsync(venue.VenueImageFile);
                    }
                    else
                    {
                        venue.Venue_Url = null; // set to null if image is uploaded
                    }
                    _context.Add(venue);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = $"Venue'{venue.Venue_Name}' created successfully.";
                    return RedirectToAction(nameof(Index));
                }
                catch(ArgumentException ex)
                {
                    ModelState.AddModelError("ImageFile", ex.Message);
                }
                catch (InvalidOperationException ex)
                {
                    ModelState.AddModelError("",$"Image upload failed:{ex.Message}");
                }

                //_context.Add(venue);
                //await _context.SaveChangesAsync();
                //return RedirectToAction(nameof(Index));
            }
            return View(venue);
        }

        // GET: Venues/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var venue = await _context.Venue.FindAsync(id);
            if (venue == null)
            {
                return NotFound();
            }
            return View(venue);
        }

        // POST: Venues/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        // POST: Venues/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Venue_Id,Venue_Name,Venue_Description,Capacity,Location,Venue_Url,VenueImageFile")] Venue venue)
        {
            if (id != venue.Venue_Id)
            {
                return NotFound();
            }
            ModelState.Remove("ImageUrl");

            if (ModelState.IsValid)
            {
                try
                {
                    if (venue.VenueImageFile != null && venue.VenueImageFile.Length > 0)
                    {

                        await _blobService.DeleteImageAsync(venue.Venue_Url);
                        venue.Venue_Url = await _blobService.UploadImageAsync(venue.VenueImageFile);

                    }
                    else
                    {
                        // Preserve the existing URL from the DB
                        var existing = await _context.Venue.AsNoTracking()
                                            .FirstOrDefaultAsync(v => v.Venue_Id == venue.Venue_Id);
                        venue.Venue_Url = existing?.Venue_Url;
                    }
                    _context.Update(venue);
                    await _context.SaveChangesAsync();
                    TempData["SucessMessage"] = $"venue {venue.Venue_Name} was updated successfully";
                    return RedirectToAction(nameof(Index));
                }
                catch (ArgumentException ex)
                {
                    ModelState.AddModelError("ImageFile", ex.Message);
                }
                catch (InvalidOperationException ex)
                {
                    ModelState.AddModelError("", $"Image upload failed: {ex.Message}");
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!VenueExists(venue.Venue_Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            return View(venue);
        }

        // GET: Venues/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var venue = await _context.Venue
                .FirstOrDefaultAsync(m => m.Venue_Id == id);
            if (venue == null)
            {
                return NotFound();
            }

            return View(venue);
        }

        // POST: Venues/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            //var venue = await _context.Venue.FirstOrDefaultAsync(e => e.Venue_Id == id);
            //ask chloe 
            var venue = await _context.Venue.Include(e => e.Bookings).FirstOrDefaultAsync(e => e.Venue_Id == id);
            if (venue == null)
            {
                return NotFound();
            }
            if (!string.IsNullOrEmpty(venue.Venue_Url))
            {
                await _blobService.DeleteImageAsync(venue.Venue_Url);
            }

            _context.Venue.Remove(venue);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"venue {venue.Venue_Name} was deleted successfully";
            return RedirectToAction(nameof(Index));
        }

        private bool VenueExists(int id)
        {
            return _context.Venue.Any(e => e.Venue_Id == id);
        }
    }
}
