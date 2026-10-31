
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MaratikBeats.Pages.Tour;

public class DetailsModel : PageModel
{
    public Concert? Concert { get; private set; }

    public void OnGet(string id)
    {
        Concert = id.ToLower() switch
        {
            "berlin" => new Concert
            {
                City = "Berlin",
                Venue = "Venue TBA",
                Date = "June 12, 2027",
                Description = "Industrial beats, heavy bass, and pure late-night energy.",
                StandardPrice = 35,
                VipPrice = 75
            },

            "prague" => new Concert
            {
                City = "Prague",
                Venue = "Venue TBA",
                Date = "June 19, 2027",
                Description = "A dark electronic atmosphere with sharp rap and silver visuals.",
                StandardPrice = 30,
                VipPrice = 65
            },

            "tbilisi" => new Concert
            {
                City = "Tbilisi",
                Venue = "Venue TBA",
                Date = "June 26, 2027",
                Description = "A hometown-inspired night of deep bass and dreamy chaos.",
                StandardPrice = 25,
                VipPrice = 55
            },

            _ => null
        };

        if (Concert is null)
        {
            Response.StatusCode = 404;
        }
    }
}

public class Concert
{
    public string City { get; set; } = "";
    public string Venue { get; set; } = "";
    public string Date { get; set; } = "";
    public string Description { get; set; } = "";
    public decimal StandardPrice { get; set; }
    public decimal VipPrice { get; set; }
}
