namespace RentalPricing.Models;

public class Apartment
{
    public int AdsId { get; set; }
    public string PropName { get; set; } = null!;
    public double? CompletionYear { get; set; }
    public string MonthlyRent { get; set; } = null!;
    public string Location { get; set; } = null!;
    public string PropertyType { get; set; } = null!;
    public string Rooms { get; set; } = null!;
    public double? Parking { get; set; }
    public double? Bathroom { get; set; }
    public string Size { get; set; } = null!;
    public string Furnished { get; set; } = null!;
    public string Facilities { get; set; } = null!;
    public string AdditionalFacilities { get; set; } = null!;
    public string Region { get; set; } = null!;
}