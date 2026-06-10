namespace RentalPricing.Models;

public class Location
{
    public int Id { get; set; }
    public int? RegionId { get; set; }
    public string Name { get; set; } = null!;

    public virtual Region? Region { get; set; }
    public virtual ICollection<Property> Property { get; set; } = new List<Property>();
}