namespace RentalPricing.Models;

public class Benefit
{
    public int Id { get; set; }
    public string Description { get; set; } = null!;

    public virtual ICollection<PropertyBenefit> PropertyBenefit { get; set; } = new List<PropertyBenefit>();
}