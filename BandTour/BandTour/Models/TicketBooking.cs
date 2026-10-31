
using System.ComponentModel.DataAnnotations;

namespace MaratikBeats.Models;

public class TicketBooking
{
    public int Id { get; set; }

    [Required]
    public string Reference { get; set; } = "";

    [Required]
    public string FullName { get; set; } = "";

    [Required]
    public string Email { get; set; } = "";

    [Required]
    public string City { get; set; } = "";

    [Required]
    public string TicketType { get; set; } = "";

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal Total { get; set; }

    public DateTime CreatedAtUtc { get; set; }
}
