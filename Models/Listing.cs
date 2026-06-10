namespace RentalPricing.Models;

public class Listing
{
    public int Id { get; set; }
    public int? PropertyId { get; set; }
    public int? MonthlyRent { get; set; }
    public DateTime? ListedAt { get; set; }

    public virtual Property? Property { get; set; }
}