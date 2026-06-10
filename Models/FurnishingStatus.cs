namespace RentalPricing.Models;

public class FurnishingStatus
{
    public int Id { get; set; }
    public string Status { get; set; } = null!;

    public virtual ICollection<Property> Property { get; set; } = new List<Property>();
}