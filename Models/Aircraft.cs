namespace Runway.Models;

// Represent an aircraft waiting to land
public class Aircraft
{
    // Flight identification
    public string FlightNumber { get; set; } = "";

    // Remaining fuel in minutes
    public int FuelMinutes { get; set; }

    // Whether the aircraft has an emergency
    public bool IsEmergency { get; set; }
}
