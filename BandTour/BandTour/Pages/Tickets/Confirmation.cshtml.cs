
using MaratikBeats.Data;
using MaratikBeats.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace MaratikBeats.Pages.Tickets;

public class ConfirmationModel : PageModel
{
    private readonly BookingDbContext _db;

    public ConfirmationModel(BookingDbContext db)
    {
        _db = db;
    }

    public TicketBooking? Booking { get; private set; }

    public async Task<IActionResult> OnGetAsync(string reference)
    {
        if (string.IsNullOrWhiteSpace(reference))
            return NotFound();

        Booking = await _db.Bookings
            .AsNoTracking()
            .SingleOrDefaultAsync(
                booking => booking.Reference == reference);

        if (Booking is null)
            return NotFound();

        return Page();
    }
}
