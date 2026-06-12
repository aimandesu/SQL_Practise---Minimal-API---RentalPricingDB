using System.Data;
using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentalPricing.Helpers.Filter;
using RentalPricing.Helpers.Response;

namespace RentalPricing.Api.Endpoints;

public static class PropertyEndpoints
{
    public static void MapPropertyEndpoints(this IEndpointRouteBuilder app)
    {
        var propertyGroup = app
            .MapGroup("api/property")
            .WithTags("Property"); //only seemingly for proper documentation only

        propertyGroup.MapGet("/", GetProperties);
    }

    private static async Task<IResult> GetProperties(
        ApplicationDbContext context, 
        [AsParameters] PropertyQueryObject query) //FromBody if we used this we don't even need to put
                                                  //parameters values as it will use the default from the class itself
    {
        var parameters = new DynamicParameters();
        parameters.Add("@PageNumber",  query.PageNumber);
        parameters.Add("@PageSize",    query.PageSize);
        
        if (query.IsDescending != null)
        {
            parameters.Add("@IsDesc", query.IsDescending);
        }
     
        if (!string.IsNullOrWhiteSpace(query.SortBy))
        {
            parameters.Add("@SortBy", query.SortBy);
        }
     
        await using var conn = context.Database.GetDbConnection();
     
        var result = await conn.QueryAsync(
            "dbo.PaginateProperty",
            parameters,
            commandType: CommandType.StoredProcedure
        );
     
        var list      = result.ToList();
        var total     = list.FirstOrDefault()?.TotalCount ?? 0;
        var totalPages = (int)Math.Ceiling(total / (double)query.PageSize);
     
        return ResultResponse<object>.Success(
            new
            {
                Data       = list,
                Page       = query.PageNumber,
                PageSize   = query.PageSize,
                TotalCount = total,
                TotalPages = totalPages
            });
    }
    
}