namespace SupermarketManagement.Models;

public class SupportTicket
{
    public int Id { get; set; }

    public string CustomerName { get; set; } = "";

    public string Subject { get; set; } = "";

    public string Description { get; set; } = "";

    public string Status { get; set; } = "Open";

    public DateTime CreatedAt { get; set; }
}