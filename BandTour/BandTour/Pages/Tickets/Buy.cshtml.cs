
using MaratikBeats.Data;
using MaratikBeats.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace MaratikBeats.Pages.Tickets;

public class BuyModel : PageModel
{
    private readonly BookingDbContext _db;

    public BuyModel(BookingDbContext db)
    {
        _db = db;
    }

    [BindProperty]
    public BookingInput Input { get; set; } = new();

    public string City { get; private set; } = "";
    public string TicketType { get; private set; } = "";
    public decimal TicketPrice { get; private set; }
    public bool ConcertFound { get; private set; }

    public void OnGet(string id, string type)
    {
        LoadConcert(id, type);
    }

    public async Task<IActionResult> OnPostAsync(
        [FromForm] string id,
        [FromForm] string type)
    {
        LoadConcert(id, type);

        if (!ConcertFound)
            return NotFound();

        if (!ModelState.IsValid)
            return Page();

        var reference = Guid.NewGuid()
            .ToString("N")[..8]
            .ToUpperInvariant();

        var booking = new TicketBooking
        {
            Reference = reference,
            FullName = Input.FullName.Trim(),
            Email = Input.Email.Trim(),
            City = City,
            TicketType = TicketType,
            Quantity = Input.Quantity,
            UnitPrice = TicketPrice,
            Total = TicketPrice * Input.Quantity,
            CreatedAtUtc = DateTime.UtcNow
        };

        _db.Bookings.Add(booking);
        await _db.SaveChangesAsync();

        return RedirectToPage(
            "/Tickets/Confirmation",
            new { reference = booking.Reference });
    }

    private void LoadConcert(string id, string type)
    {
        City = (id ?? "").ToLowerInvariant() switch
        {
            "berlin" => "Berlin",
            "prague" => "Prague",
            "tbilisi" => "Tbilisi",
            _ => ""
        };

        TicketType = (type ?? "").ToLowerInvariant() switch
        {
            "standard" => "Standard",
            "vip" => "VIP",
            _ => ""
        };

        ConcertFound = City != "" && TicketType != "";

        if (!ConcertFound)
            return;

        TicketPrice = (City, TicketType) switch
        {
            ("Berlin", "Standard") => 35m,
            ("Berlin", "VIP") => 75m,
            ("Prague", "Standard") => 30m,
            ("Prague", "VIP") => 65m,
            ("Tbilisi", "Standard") => 25m,
            ("Tbilisi", "VIP") => 55m,
            _ => 0m
        };
    }
}

public class BookingInput
{
    [Required]
    [StringLength(80, MinimumLength = 2)]
    public string FullName { get; set; } = "";

    [Required]
    [EmailAddress]
    public string Email { get; set; } = "";

    [Range(1, 6, ErrorMessage = "Choose between 1 and 6 tickets.")]
    public int Quantity { get; set; } = 1;
}
