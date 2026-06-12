using Microsoft.AspNetCore.Mvc;
using RentalPricing.Helpers.Response;
using RentalPricing.IRepository;
using RentalPricing.Models;

namespace RentalPricing.Api.Endpoints;

public static class FurnishingStatusEndpoints
{
    public static void MapFurnishingStatusEndpoints(this IEndpointRouteBuilder app)
    {
        var propertyGroup = app
            .MapGroup("api/furnishing-status")
            .WithTags("FurnishingStatus");

        propertyGroup.MapGet("/", GetFurnishingStatus);
    }

    private static async Task<IResult> GetFurnishingStatus(
        [FromServices] IFurnishingStatusRepository repository, //seems like [FromServices] only needed in old .NET
        [FromQuery] int? id = null)
    {
        var data = await repository.GetAll(id);
        
        return ResultResponse<List<FurnishingStatus>>.Success(
            data);
    }
    
}