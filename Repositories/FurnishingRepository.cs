using RentalPricing.IRepository;
using RentalPricing.Models;

namespace RentalPricing.Repositories;

public class FurnishingRepository(ApplicationDbContext context)
    : BaseRepository<FurnishingStatus>(context), IFurnishingStatusRepository
{
    public override Task<List<FurnishingStatus>> GetAll(object? id = null)
    {
        return base.GetAll(id);
    }
}