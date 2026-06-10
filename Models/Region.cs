namespace RentalPricing.Models;

public class Region
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;

    public virtual ICollection<Location> Location { get; set; } = new List<Location>();
}