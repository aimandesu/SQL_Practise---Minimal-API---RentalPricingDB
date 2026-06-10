namespace RentalPricing.Models;

public class PropertyFacility
{
    public int Id { get; set; }
    public int? FacilityId { get; set; }

    public virtual Property Property { get; set; } = null!;
    public virtual Facility? Facility { get; set; }
}