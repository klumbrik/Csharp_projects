
using MaratikBeats.Data;
using MaratikBeats.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace MaratikBeats.Pages.Admin
{
    public class BookingsModel : PageModel
    {
        private readonly BookingDbContext _db;

        public BookingsModel(BookingDbContext db)
        {
            _db = db;
        }

        public IList<TicketBooking> Bookings { get; set; }
            = new List<TicketBooking>();

        public async Task OnGetAsync()
        {
            Bookings = await _db.Bookings
                .AsNoTracking()
                .OrderByDescending(booking => booking.CreatedAtUtc)
                .ToListAsync();
        }
    }
}
