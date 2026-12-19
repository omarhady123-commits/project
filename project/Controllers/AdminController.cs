using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using project.Data;
using project.Models;

namespace project.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly ApplicationDbContext _context;

    public AdminController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Items()
    {
        var items = await _context.Items.OrderBy(item => item.Title).ToListAsync();
        return View(items);
    }

    [HttpGet]
    public IActionResult CreateItem() => View(new Item());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateItem(Item item)
    {
        if (!ModelState.IsValid) return View(item);
        _context.Items.Add(item);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Item created successfully.";
        return RedirectToAction(nameof(Items));
    }

    [HttpGet]
    public async Task<IActionResult> EditItem(int id)
    {
        var item = await _context.Items.FindAsync(id);
        return item == null ? NotFound() : View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditItem(Item item)
    {
        if (!ModelState.IsValid) return View(item);
        var existing = await _context.Items.FindAsync(item.Id);
        if (existing == null) return NotFound();

        existing.Title = item.Title;
        existing.Description = item.Description;
        existing.Price = item.Price;
        existing.CapacityOrSlotInfo = item.CapacityOrSlotInfo;
        existing.IsAvailable = item.IsAvailable;

        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Item updated successfully.";
        return RedirectToAction(nameof(Items));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteItem(int id)
    {
        var item = await _context.Items.FindAsync(id);
        if (item == null)
        {
            TempData["ErrorMessage"] = "Item not found.";
            return RedirectToAction(nameof(Items));
        }

        _context.Items.Remove(item);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Item deleted successfully.";
        return RedirectToAction(nameof(Items));
    }

    [HttpGet]
    public async Task<IActionResult> Bookings()
    {
        var bookings = await _context.Bookings
            .Include(booking => booking.User)
            .Include(booking => booking.Item)
            .OrderByDescending(booking => booking.StartAt)
            .ToListAsync();
        return View(bookings);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmBooking(int id)
    {
        var booking = await _context.Bookings.Include(current => current.Item).FirstOrDefaultAsync(current => current.Id == id);
        if (booking == null) return RedirectWithError(nameof(Bookings), "Booking not found.");
        if (booking.Status == BookingStatus.Cancelled) return RedirectWithError(nameof(Bookings), "Cancelled booking cannot be confirmed.");
        if (booking.Status == BookingStatus.Confirmed) return RedirectWithError(nameof(Bookings), "Booking already confirmed.");

        var hasOverlappingConfirmed = await _context.Bookings.AnyAsync(current =>
            current.Id != booking.Id &&
            current.ItemId == booking.ItemId &&
            current.Status == BookingStatus.Confirmed &&
            booking.StartAt < current.EndAt &&
            booking.EndAt > current.StartAt);

        if (hasOverlappingConfirmed) return RedirectWithError(nameof(Bookings), "Overlapping confirmed booking already exists.");

        booking.Status = BookingStatus.Confirmed;
        if (booking.Item != null) booking.Item.IsAvailable = false;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return RedirectWithError(nameof(Bookings), "Could not confirm booking due to slot conflict.");
        }

        TempData["SuccessMessage"] = "Booking confirmed.";
        return RedirectToAction(nameof(Bookings));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelBooking(int id)
    {
        var booking = await _context.Bookings.Include(current => current.Item).FirstOrDefaultAsync(current => current.Id == id);
        if (booking == null) return RedirectWithError(nameof(Bookings), "Booking not found.");
        if (booking.Status == BookingStatus.Cancelled) return RedirectWithError(nameof(Bookings), "Booking already cancelled.");

        var wasConfirmed = booking.Status == BookingStatus.Confirmed;
        booking.Status = BookingStatus.Cancelled;

        if (wasConfirmed && booking.Item != null)
        {
            var hasOtherConfirmed = await _context.Bookings.AnyAsync(current =>
                current.Id != booking.Id &&
                current.ItemId == booking.ItemId &&
                current.Status == BookingStatus.Confirmed &&
                booking.StartAt < current.EndAt &&
                booking.EndAt > current.StartAt);

            if (!hasOtherConfirmed) booking.Item.IsAvailable = true;
        }

        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Booking cancelled.";
        return RedirectToAction(nameof(Bookings));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteBooking(int id)
    {
        var booking = await _context.Bookings.Include(current => current.Item).FirstOrDefaultAsync(current => current.Id == id);
        if (booking == null) return RedirectWithError(nameof(Bookings), "Booking not found.");

        var wasConfirmed = booking.Status == BookingStatus.Confirmed;
        _context.Bookings.Remove(booking);

        if (wasConfirmed && booking.Item != null)
        {
            var hasOtherConfirmed = await _context.Bookings.AnyAsync(current =>
                current.Id != id &&
                current.ItemId == booking.ItemId &&
                current.Status == BookingStatus.Confirmed &&
                booking.StartAt < current.EndAt &&
                booking.EndAt > current.StartAt);

            if (!hasOtherConfirmed) booking.Item.IsAvailable = true;
        }

        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Booking deleted.";
        return RedirectToAction(nameof(Bookings));
    }

    private IActionResult RedirectWithError(string action, string errorMessage)
    {
        TempData["ErrorMessage"] = errorMessage;
        return RedirectToAction(action);
    }
}
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using project.Data;
using project.Models;

namespace project.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly ApplicationDbContext _context;

    public AdminController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Items()
    {
        var items = await _context.Items.OrderBy(item => item.Title).ToListAsync();
        return View(items);
    }

    [HttpGet]
    public IActionResult CreateItem() => View(new Item());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateItem(Item item)
    {
        if (!ModelState.IsValid)
        {
            return View(item);
        }

        _context.Items.Add(item);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Item created successfully.";
        return RedirectToAction(nameof(Items));
    }

    [HttpGet]
    public async Task<IActionResult> EditItem(int id)
    {
        var item = await _context.Items.FindAsync(id);
        if (item == null)
        {
            return NotFound();
        }

        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditItem(Item item)
    {
        if (!ModelState.IsValid)
        {
            return View(item);
        }

        var existing = await _context.Items.FindAsync(item.Id);
        if (existing == null)
        {
            return NotFound();
        }

        existing.Title = item.Title;
        existing.Description = item.Description;
        existing.Price = item.Price;
        existing.CapacityOrSlotInfo = item.CapacityOrSlotInfo;
        existing.IsAvailable = item.IsAvailable;

        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Item updated successfully.";
        return RedirectToAction(nameof(Items));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteItem(int id)
    {
        var item = await _context.Items.FindAsync(id);
        if (item == null)
        {
            TempData["ErrorMessage"] = "Item not found.";
            return RedirectToAction(nameof(Items));
        }

        _context.Items.Remove(item);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Item deleted successfully.";
        return RedirectToAction(nameof(Items));
    }

    [HttpGet]
    public async Task<IActionResult> Bookings()
    {
        var bookings = await _context.Bookings
            .Include(booking => booking.User)
            .Include(booking => booking.Item)
            .OrderByDescending(booking => booking.StartAt)
            .ToListAsync();

        return View(bookings);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmBooking(int id)
    {
        var booking = await _context.Bookings
            .Include(current => current.Item)
            .FirstOrDefaultAsync(current => current.Id == id);
        if (booking == null)
        {
            TempData["ErrorMessage"] = "Booking not found.";
            return RedirectToAction(nameof(Bookings));
        }

        if (booking.Status == BookingStatus.Cancelled)
        {
            TempData["ErrorMessage"] = "Cancelled booking cannot be confirmed.";
            return RedirectToAction(nameof(Bookings));
        }

        if (booking.Status == BookingStatus.Confirmed)
        {
            TempData["ErrorMessage"] = "Booking already confirmed.";
            return RedirectToAction(nameof(Bookings));
        }

        var hasOverlappingConfirmed = await _context.Bookings.AnyAsync(current =>
            current.Id != booking.Id &&
            current.ItemId == booking.ItemId &&
            current.Status == BookingStatus.Confirmed &&
            booking.StartAt < current.EndAt &&
            booking.EndAt > current.StartAt);

        if (hasOverlappingConfirmed)
        {
            TempData["ErrorMessage"] = "Overlapping confirmed booking already exists.";
            return RedirectToAction(nameof(Bookings));
        }

        booking.Status = BookingStatus.Confirmed;
        if (booking.Item != null)
        {
            booking.Item.IsAvailable = false;
        }

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            TempData["ErrorMessage"] = "Could not confirm booking due to slot conflict.";
            return RedirectToAction(nameof(Bookings));
        }

        TempData["SuccessMessage"] = "Booking confirmed.";
        return RedirectToAction(nameof(Bookings));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelBooking(int id)
    {
        var booking = await _context.Bookings
            .Include(current => current.Item)
            .FirstOrDefaultAsync(current => current.Id == id);
        if (booking == null)
        {
            TempData["ErrorMessage"] = "Booking not found.";
            return RedirectToAction(nameof(Bookings));
        }

        if (booking.Status == BookingStatus.Cancelled)
        {
            TempData["ErrorMessage"] = "Booking already cancelled.";
            return RedirectToAction(nameof(Bookings));
        }

        var wasConfirmed = booking.Status == BookingStatus.Confirmed;
        booking.Status = BookingStatus.Cancelled;

        if (wasConfirmed && booking.Item != null)
        {
            var hasOtherConfirmed = await _context.Bookings.AnyAsync(current =>
                current.Id != booking.Id &&
                current.ItemId == booking.ItemId &&
                current.Status == BookingStatus.Confirmed &&
                booking.StartAt < current.EndAt &&
                booking.EndAt > current.StartAt);

            if (!hasOtherConfirmed)
            {
                booking.Item.IsAvailable = true;
            }
        }

        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Booking cancelled.";
        return RedirectToAction(nameof(Bookings));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteBooking(int id)
    {
        var booking = await _context.Bookings
            .Include(current => current.Item)
            .FirstOrDefaultAsync(current => current.Id == id);
        if (booking == null)
        {
            TempData["ErrorMessage"] = "Booking not found.";
            return RedirectToAction(nameof(Bookings));
        }

        var wasConfirmed = booking.Status == BookingStatus.Confirmed;
        _context.Bookings.Remove(booking);

        if (wasConfirmed && booking.Item != null)
        {
            var hasOtherConfirmed = await _context.Bookings.AnyAsync(current =>
                current.Id != id &&
                current.ItemId == booking.ItemId &&
                current.Status == BookingStatus.Confirmed &&
                booking.StartAt < current.EndAt &&
                booking.EndAt > current.StartAt);

            if (!hasOtherConfirmed)
            {
                booking.Item.IsAvailable = true;
            }
        }

        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Booking deleted.";
        return RedirectToAction(nameof(Bookings));
    }
}
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using project.Data;
using project.Models;

namespace project.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly ApplicationDbContext _context;

    public AdminController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var bookings = await _context.Bookings
            .Include(booking => booking.User)
            .Include(booking => booking.Appointment)
            .OrderBy(booking => booking.Appointment!.Date)
            .ThenBy(booking => booking.Appointment!.Time)
            .ToListAsync();

        return View(bookings);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Confirm(int id)
    {
        var booking = await _context.Bookings
            .Include(currentBooking => currentBooking.Appointment)
            .FirstOrDefaultAsync(currentBooking => currentBooking.Id == id);

        if (booking == null)
        {
            TempData["ErrorMessage"] = "Booking was not found.";
            return RedirectToAction(nameof(Index));
        }

        if (booking.Status == BookingStatus.Cancelled)
        {
            TempData["ErrorMessage"] = "Cancelled bookings cannot be confirmed.";
            return RedirectToAction(nameof(Index));
        }

        if (booking.Status == BookingStatus.Confirmed)
        {
            TempData["ErrorMessage"] = "This booking is already confirmed.";
            return RedirectToAction(nameof(Index));
        }

        var hasAnotherConfirmedBooking = await _context.Bookings.AnyAsync(currentBooking =>
            currentBooking.Id != id &&
            currentBooking.AppointmentId == booking.AppointmentId &&
            currentBooking.Status == BookingStatus.Confirmed);

        if (hasAnotherConfirmedBooking)
        {
            TempData["ErrorMessage"] = "This appointment already has a confirmed booking.";
            return RedirectToAction(nameof(Index));
        }

        booking.Status = BookingStatus.Confirmed;

        if (booking.Appointment != null)
        {
            booking.Appointment.IsAvailable = false;
        }

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            TempData["ErrorMessage"] = "This appointment already has a confirmed booking.";
            return RedirectToAction(nameof(Index));
        }

        TempData["SuccessMessage"] = "Booking confirmed successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var booking = await _context.Bookings
            .Include(currentBooking => currentBooking.Appointment)
            .FirstOrDefaultAsync(currentBooking => currentBooking.Id == id);

        if (booking == null)
        {
            TempData["ErrorMessage"] = "Booking was not found.";
            return RedirectToAction(nameof(Index));
        }

        var hasOtherConfirmedBooking = await _context.Bookings.AnyAsync(currentBooking =>
            currentBooking.Id != id &&
            currentBooking.AppointmentId == booking.AppointmentId &&
            currentBooking.Status == BookingStatus.Confirmed);

        if (booking.Appointment != null &&
            booking.Status == BookingStatus.Confirmed &&
            !hasOtherConfirmedBooking)
        {
            // Only release the slot when no confirmed booking is using it.
            booking.Appointment.IsAvailable = true;
        }

        _context.Bookings.Remove(booking);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Booking deleted successfully.";
        return RedirectToAction(nameof(Index));
    }
}
