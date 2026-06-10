namespace RentalPricing.Models;

public class PropertyBenefit
{
    public int Id { get; set; }
    public int? BenefitId { get; set; }

    public virtual Benefit? Benefit { get; set; }
    public virtual Property Property { get; set; } = null!;
}