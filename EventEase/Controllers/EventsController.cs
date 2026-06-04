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
//=============================================================================
// CODE ATTRIBUTION — EventsController.cs
//=============================================================================

// Usage  : [ValidateAntiForgeryToken] — CSRF protection on all POST actions
// Author : Microsoft
// Link   : https://learn.microsoft.com/en-us/aspnet/core/security/anti-request-forgery
// Date Accessed: 7 May 2026

// Usage  : [Bind] attribute — overposting/mass assignment protection on
//          Create and Edit POST actions
// Author : Microsoft
// Link   : https://learn.microsoft.com/en-us/aspnet/mvc/overview/getting-started/getting-started-with-ef-using-mvc/implementing-basic-crud-functionality-with-the-entity-framework-in-asp-net-mvc-application#overposting
// Date Accessed: 7 May 2026

// Usage  : ModelState.Remove("ImageUrl") — suppressing validation on a
//          field not submitted in the form, preventing false ModelState
//          failures on optional file-upload fields
// Author : Stack Overflow
// Link   : https://stackoverflow.com/q/6280506
// Date Accessed: 7 May 2026

// Usage  : DbUpdateConcurrencyException — catching optimistic concurrency
//          conflicts in the Edit POST action and re-checking entity existence
//          before deciding whether to re-throw or return NotFound
// Author : Microsoft
// Link   : https://learn.microsoft.com/en-us/ef/core/saving/concurrency
// Date Accessed: 7 May 2026

// Usage  : Azure Blob Storage — async image upload and delete via a custom
//          BlobService wrapper around the Azure.Storage.Blobs SDK
// Author : Microsoft
// Link   : https://learn.microsoft.com/en-us/azure/storage/blobs/storage-blob-dotnet-get-started
// Date Accessed: 7 May 2026

// Usage  : @ prefix on reserved keyword identifier (@event) — escaping
//          C# reserved words for use as variable names
// Author : Microsoft
// Link   : https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/tokens/verbatim
// Date Accessed: 7 May 2026

//=============================================================================
// AI USE DECLARATION — EventsController.cs
//=============================================================================

// Portions of this controller were developed with the assistance of
// Claude (Anthropic), an AI assistant.
//
// AI was used to assist with:
//   - Structuring exception handling blocks (ArgumentException,
//     InvalidOperationException, DbUpdateConcurrencyException)
//   - Blob image upload/delete lifecycle within Create, Edit, and Delete
//   - ModelState.Remove() pattern for optional file-upload fields
//
// The following link leads to a conversation log relevant to this content:
// Link: https://claude.ai/share/2be08082-ff2c-49f1-b5a4-44c26e0f9782
//
// Note: All AI-generated suggestions were reviewed, tested, and adapted
// by the me before inclusion in this codebase.

//=============================================================================
namespace EventEase.Controllers
{
    public class EventsController : Controller
    {
        private readonly EventEaseContext _context;
        private readonly BlobService _blobService;

        public EventsController(EventEaseContext context, BlobService blobService)
        {
            _context = context;
            _blobService = blobService;
        }

        // GET: Events
        public async Task<IActionResult> Index()
        {
            return View(await _context.Event.ToListAsync());
        }

        // GET: Events/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var @event = await _context.Event
                .FirstOrDefaultAsync(m => m.Event_Id == id);
            if (@event == null)
            {
                return NotFound();
            }

            return View(@event);
        }

        // GET: Events/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Events/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Event_Id,Event_Name,EventType,StartDate,EndDate,ImageFile")] Event @event)
        {
            ModelState.Remove("ImageUrl");
            if (ModelState.IsValid)
            {
                try
                {
                    if (@event.ImageFile != null && @event.ImageFile.Length > 0)
                    {
                        @event.ImageUrl = await _blobService.UploadImageAsync(@event.ImageFile);
                    }
                    else
                    {
                        @event.ImageUrl= null;
                    }
                    _context.Add(@event);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = $"Event {@event.Event_Name} was added successfully";
                    return RedirectToAction(nameof(Index));

                }
                catch(ArgumentException ex)
                {
                    ModelState.AddModelError("ImageFile", ex.Message);
                }
                catch(InvalidOperationException ex)
                {
                    ModelState.AddModelError("", $"Image uplaod failed: {ex.Message}");
                }
            }
            return View(@event);
        }

        // GET: Events/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var @event = await _context.Event.FindAsync(id);
            if (@event == null)
            {
                return NotFound();
            }
            return View(@event);
        }

        // POST: Events/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Event_Id,Event_Name,EventType,StartDate,EndDate,ImageUrl,ImageFile")] Event @event)
        {
            if (id != @event.Event_Id)
            {
                return NotFound();
            }
            ModelState.Remove("ImageUrl");
            

            if (ModelState.IsValid)
            {
                try
                {
                    if (@event.ImageFile != null && @event.ImageFile.Length > 0)
                    {
                        await _blobService.DeleteImageAsync(@event.ImageUrl);
                        @event.ImageUrl = await _blobService.UploadImageAsync(@event.ImageFile);
                    }
                    _context.Update(@event);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = $"event {@event.Event_Name} was updated successfully";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EventExists(@event.Event_Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                catch (ArgumentException ex)
                {
                    ModelState.AddModelError("ImageFile", ex.Message);
                }
                catch (InvalidOperationException ex)
                {
                    ModelState.AddModelError("", $"Image uplaod failed: {ex.Message}");
                }
                
            }
            return View(@event);
        }

        // GET: Events/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var @event = await _context.Event
                .FirstOrDefaultAsync(m => m.Event_Id == id);
            if (@event == null)
            {
                return NotFound();
            }

            return View(@event);
        }

        // POST: Events/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var @event = await _context.Event.FirstAsync(e => e.Event_Id == id);
            if (@event == null)
            {
                return NotFound();
            }
            if (@event.ImageFile != null)
            {
                await _blobService.DeleteImageAsync(@event.ImageUrl);
            }

            _context.Event.Remove(@event);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"event {@event.Event_Name} was deleted successfully";
            return RedirectToAction(nameof(Index));
        }

        private bool EventExists(int id)
        {
            return _context.Event.Any(e => e.Event_Id == id);
        }
    }
}
