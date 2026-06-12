using System.Data;
using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentalPricing;
using RentalPricing.Api.Endpoints;
using RentalPricing.Helpers.Filter;
using RentalPricing.Helpers.Response;
using RentalPricing.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureDiService();
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
  
}

app.UseHttpsRedirection();
app.MapPropertyEndpoints();
app.MapFurnishingStatusEndpoints();

//--------------------------------------------redundant example--------------------------------------
// app.MapGet("/property", async (
//     ApplicationDbContext context,
//     [FromBody] PropertyQueryObject query) =>
// {
//     var parameters = new DynamicParameters();
//     parameters.Add("@PageNumber",  query.PageNumber);
//     parameters.Add("@PageSize",    query.PageSize);
//     parameters.Add("@IsDesc",      query.IsDescending);
//     
//     if (!string.IsNullOrWhiteSpace(query.SortBy))
//     {
//         parameters.Add("@SortBy", query.SortBy);
//     }
//     
//     await using var conn = context.Database.GetDbConnection();
//     
//     var result = await conn.QueryAsync(
//         "dbo.PaginateProperty",
//         parameters,
//         commandType: CommandType.StoredProcedure
//     );
//     
//     var list      = result.ToList();
//     var total     = list.FirstOrDefault()?.TotalCount ?? 0;
//     var totalPages = (int)Math.Ceiling(total / (double)query.PageSize);
//
//     return Results.Ok(new
//     {
//         Data       = list,
//         Page       = query.PageNumber,
//         PageSize   = query.PageSize,
//         TotalCount = total,
//         TotalPages = totalPages
//     });
//
// });

app.Run();