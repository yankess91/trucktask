using Erp.Api.Contracts;
using Erp.Application.Commands;
using Erp.Application.Common;
using Erp.Application.Dtos;
using Erp.Application.Queries;
using Erp.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Erp.Api.Controllers;

[ApiController]
[Route("api/trucks")]
public class TrucksController(TruckCommandService commandService, TruckQueryService queryService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(CreateTruckRequest request, CancellationToken ct)
    {
        var created = await commandService.CreateAsync(new CreateTruckCommand(request.Code, request.Name, request.Description), ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TruckDto>> GetById(Guid id, CancellationToken ct)
    {
        var truck = await queryService.GetByIdAsync(new GetTruckByIdQuery(id), ct);
        return Ok(truck);
    }

    [HttpGet]
    public async Task<ActionResult<PagedResponse<TruckListItemDto>>> GetList([FromQuery] TruckListQueryParameters query, CancellationToken ct)
    {
        var response = await queryService.GetAsync(new GetTrucksQuery(query.Search, query.Status, query.SortBy, query.SortDirection, query.PageNumber, query.PageSize), ct);
        return Ok(response);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<TruckDto>> Update(Guid id, UpdateTruckRequest request, CancellationToken ct)
    {
        var updated = await commandService.UpdateAsync(new UpdateTruckCommand(id, request.Code, request.Name, request.Description), ct);
        return Ok(updated);
    }

    [HttpPatch("{id:guid}/status")]
    public async Task<ActionResult<TruckDto>> ChangeStatus(Guid id, ChangeTruckStatusRequest request, CancellationToken ct)
    {
        var updated = await commandService.ChangeStatusAsync(new ChangeTruckStatusCommand(id, request.Status), ct);
        return Ok(updated);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await commandService.DeleteAsync(new DeleteTruckCommand(id), ct);
        return NoContent();
    }
}