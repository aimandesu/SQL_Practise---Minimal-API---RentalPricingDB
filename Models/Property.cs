namespace RentalPricing.Models;

public class Property
{
    public int Id { get; set; }
    public string PropertyName { get; set; } = null!;
    public int? CompletionYear { get; set; }
    public string Rooms { get; set; } = null!;
    public int? Bathrooms { get; set; }
    public int? ParkingSpots { get; set; }
    public string SizeSqft { get; set; } = null!;
    public int? LocationId { get; set; }
    public int? PropertyTypeId { get; set; }
    public int? FurnishingStatusId { get; set; }

    public virtual FurnishingStatus? FurnishingStatus { get; set; }
    public virtual PropertyType? PropertyType { get; set; }
    public virtual Location? Location { get; set; }
    public virtual ICollection<PropertyFacility> PropertyFacility { get; set; } = new List<PropertyFacility>();
    public virtual ICollection<PropertyBenefit> PropertyBenefit { get; set; } = new List<PropertyBenefit>();
    public virtual ICollection<Listing> Listing { get; set; } = new List<Listing>();
}