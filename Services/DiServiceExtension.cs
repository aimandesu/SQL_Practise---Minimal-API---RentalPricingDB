using RentalPricing.IRepository;
using RentalPricing.Repositories;

namespace RentalPricing.Services;

public static class DiServiceExtension
{
    public static void ConfigureDiService(this IServiceCollection services)
    {
        services.AddScoped<IFurnishingStatusRepository, FurnishingRepository>();
    }
}