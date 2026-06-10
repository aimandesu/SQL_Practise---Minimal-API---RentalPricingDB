namespace RentalPricing.Models;

public class Facility
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Category { get; set; } = null!;

    public virtual ICollection<PropertyFacility> PropertyFacility { get; set; } = new List<PropertyFacility>();
}