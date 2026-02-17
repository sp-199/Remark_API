using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Remark_API.Data;
using Remark_API.Models;

namespace Remark_API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookingsController : ControllerBase
{
    private readonly RemarkDbContext _context;

    public BookingsController(RemarkDbContext context)
    {
        _context = context;
    }

    // GET: api/bookings
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Booking>>> GetBookings()
    {
        return await _context.Bookings
            .Include(b => b.User)
            .Include(b => b.Service)
            .ToListAsync();
    }

    // POST: api/bookings
    [HttpPost]
    public async Task<ActionResult<Booking>> CreateBooking(Booking booking)
    {
        // 1️⃣ Check for conflicts
        bool conflict = await _context.Bookings.AnyAsync(b =>
            b.ServiceId == booking.ServiceId &&
            b.StartTime < booking.EndTime &&
            booking.StartTime < b.EndTime
        );

        if (conflict)
            return BadRequest("This service is already booked during the selected time.");

        // 2️⃣ Add booking
        _context.Bookings.Add(booking);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetBookings), new { id = booking.Id }, booking);
    }

    // DELETE: api/bookings/1
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBooking(int id)
    {
        var booking = await _context.Bookings.FindAsync(id);
        if (booking == null)
            return NotFound();

        _context.Bookings.Remove(booking);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
