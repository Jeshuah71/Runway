using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Runway.Models;

namespace Runway.Pages;

public class IndexModel : PageModel
{
    // Create a list of aircraft waiting to land
    public List<Aircraft> Aircrafts { get; set; } = new()
    {
        new Aircraft
        {
            FlightNumber = "Delta 204",
            FuelMinutes = 45,
            IsEmergency = false
        },
        new Aircraft
        {
            FlightNumber = "United 108",
            FuelMinutes = 15,
            IsEmergency = false
        },
        new Aircraft
        {
            FlightNumber = "American 320",
            FuelMinutes = 30,
            IsEmergency = true
        }
    };

    // Handle the initial page request
    public void OnGet()
    {

    }

    // Calculate the landing order
    public void OnPost()
    {
        Aircrafts = Aircrafts
            .OrderByDescending(a => a.IsEmergency)
            .ThenBy(a => a.FuelMinutes)
            .ToList();
    }
}
