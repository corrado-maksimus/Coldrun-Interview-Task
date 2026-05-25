using ERP.API.Common;
using ERP.Application.Common.Models;
using ERP.Application.Trucks.Commands;
using ERP.Application.Trucks.Queries;
using ERP.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Trucks;

public sealed class TrucksEndpoints : IEndpointDefinition
{
    public void Register(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/trucks").WithTags("Trucks");

        group.MapGet("/", GetAll);
        group.MapGet("/{id:guid}", GetById);
        group.MapPost("/", Create);
        group.MapPut("/{id:guid}", Update);
        group.MapDelete("/{id:guid}", Delete);
    }

    private static async Task<IResult> GetAll(
        GetTrucksHandler handler,
        CancellationToken cancellationToken,
        string? code = null,
        string? name = null,
        TruckStatus? status = null,
        string? sortBy = null,
        bool sortDescending = false,
        int page = 1,
        int pageSize = 20)
    {
        var filter = new TruckFilter
        {
            Code = code,
            Name = name,
            Status = status,
            SortBy = sortBy,
            SortDescending = sortDescending,
            Page = page,
            PageSize = pageSize,
        };

        var result = await handler.HandleAsync(new GetTrucksQuery(filter), cancellationToken);
        return Results.Ok(result);
    }

    private static async Task<IResult> GetById(
        Guid id,
        GetTruckHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(new GetTruckQuery(id), cancellationToken);
        return Results.Ok(result);
    }

    private static async Task<IResult> Create(
        [FromBody] CreateTruckRequest request,
        CreateTruckHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(
            new CreateTruckCommand(request.Code, request.Name, request.Description),
            cancellationToken);

        return Results.Created($"/api/trucks/{result.Id}", result);
    }

    private static async Task<IResult> Update(
        Guid id,
        [FromBody] UpdateTruckRequest request,
        UpdateTruckHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(
            new UpdateTruckCommand(id, request.Name, request.Status, request.Description),
            cancellationToken);

        return Results.Ok(result);
    }

    private static async Task<IResult> Delete(
        Guid id,
        DeleteTruckHandler handler,
        CancellationToken cancellationToken)
    {
        await handler.HandleAsync(new DeleteTruckCommand(id), cancellationToken);
        return Results.NoContent();
    }
}
