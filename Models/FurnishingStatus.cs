using System.ComponentModel.DataAnnotations;

namespace RentalPricing.Models;

public sealed class FurnishingStatus
{
    public int Id { get; set; }
    [MaxLength(50)]
    public string? Status { get; set; }

    public ICollection<Property> Property { get; set; } = new List<Property>();
}