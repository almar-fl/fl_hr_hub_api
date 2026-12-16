using HRHub.Api.Dtos;
using HRHub.Domain.Entities;
using HRHub.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HRHub.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class MaritalStatusesController : ControllerBase
{
    private readonly AppDbContext _db;

    public MaritalStatusesController(AppDbContext db) => _db = db;

    private static MaritalStatusDto ToDto(MaritalStatus m) =>
        new(m.Id, m.Name, m.Code, m.StatusId, m.Status?.Name, m.CreatedBy, m.CreatedDate, m.ModifiedBy, m.ModifiedDate);

    [HttpGet]
    public async Task<ActionResult<IEnumerable<MaritalStatusDto>>> GetAll(CancellationToken ct)
    {
        var items = await _db.MaritalStatuses.AsNoTracking().Include(x => x.Status).OrderBy(x => x.Name).ToListAsync(ct);
        return Ok(items.Select(ToDto));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<MaritalStatusDto>> GetById(int id, CancellationToken ct)
    {
        var item = await _db.MaritalStatuses.AsNoTracking().Include(x => x.Status).FirstOrDefaultAsync(x => x.Id == id, ct);
        return item is null ? NotFound() : Ok(ToDto(item));
    }

    [HttpPost]
    public async Task<ActionResult<MaritalStatusDto>> Create(UpsertMaritalStatusRequest request, CancellationToken ct)
    {
        if (!await _db.Statuses.AnyAsync(s => s.Id == request.StatusId, ct))
            return BadRequest($"StatusId {request.StatusId} does not exist.");

        var entity = new MaritalStatus { Name = request.Name, Code = request.Code, StatusId = request.StatusId };
        _db.MaritalStatuses.Add(entity);
        await _db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, ToDto(entity));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpsertMaritalStatusRequest request, CancellationToken ct)
    {
        var entity = await _db.MaritalStatuses.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return NotFound();

        if (!await _db.Statuses.AnyAsync(s => s.Id == request.StatusId, ct))
            return BadRequest($"StatusId {request.StatusId} does not exist.");

        entity.Name = request.Name;
        entity.Code = request.Code;
        entity.StatusId = request.StatusId;

        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    /// <summary>
    /// Soft-deletes the marital status: no row is physically removed - StatusId is re-pointed at
    /// the Status row whose Code is "DEL" instead.
    /// </summary>
    [HttpPatch("{id:int}")]
    public async Task<IActionResult> SoftDelete(int id, CancellationToken ct)
    {
        var entity = await _db.MaritalStatuses.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return NotFound();

        var deletedStatusId = await _db.GetDeletedStatusIdAsync(ct);
        if (deletedStatusId is null)
            return Conflict($"No Status with Code '{AppDbContextExtensions.DeletedStatusCode}' exists. Create one first (POST /api/statuses).");

        entity.StatusId = deletedStatusId.Value;
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }
}
