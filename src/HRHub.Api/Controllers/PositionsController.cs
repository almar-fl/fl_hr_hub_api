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
public class PositionsController : ControllerBase
{
    private readonly AppDbContext _db;

    public PositionsController(AppDbContext db) => _db = db;

    private static PositionDto ToDto(Position p) =>
        new(p.Id, p.CompanyId, p.Company?.Name, p.DepartmentId, p.Department?.Name, p.Name, p.Code,
            p.StatusId, p.Status?.Name, p.CreatedBy, p.CreatedDate, p.ModifiedBy, p.ModifiedDate);

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PositionDto>>> GetAll(CancellationToken ct)
    {
        var items = await _db.Positions.AsNoTracking()
            .Include(x => x.Company)
            .Include(x => x.Department)
            .Include(x => x.Status)
            .OrderBy(x => x.Name)
            .ToListAsync(ct);
        return Ok(items.Select(ToDto));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PositionDto>> GetById(int id, CancellationToken ct)
    {
        var item = await _db.Positions.AsNoTracking()
            .Include(x => x.Company)
            .Include(x => x.Department)
            .Include(x => x.Status)
            .FirstOrDefaultAsync(x => x.Id == id, ct);
        return item is null ? NotFound() : Ok(ToDto(item));
    }

    [HttpPost]
    public async Task<ActionResult<PositionDto>> Create(UpsertPositionRequest request, CancellationToken ct)
    {
        if (!await _db.Companies.AnyAsync(c => c.Id == request.CompanyId, ct))
            return BadRequest($"CompanyId {request.CompanyId} does not exist.");
        if (!await _db.Departments.AnyAsync(d => d.Id == request.DepartmentId && d.CompanyId == request.CompanyId, ct))
            return BadRequest($"DepartmentId {request.DepartmentId} does not exist under CompanyId {request.CompanyId}.");
        if (!await _db.Statuses.AnyAsync(s => s.Id == request.StatusId, ct))
            return BadRequest($"StatusId {request.StatusId} does not exist.");

        var entity = new Position
        {
            CompanyId = request.CompanyId,
            DepartmentId = request.DepartmentId,
            Name = request.Name,
            Code = request.Code,
            StatusId = request.StatusId
        };
        _db.Positions.Add(entity);
        await _db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, ToDto(entity));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpsertPositionRequest request, CancellationToken ct)
    {
        var entity = await _db.Positions.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return NotFound();

        if (!await _db.Companies.AnyAsync(c => c.Id == request.CompanyId, ct))
            return BadRequest($"CompanyId {request.CompanyId} does not exist.");
        if (!await _db.Departments.AnyAsync(d => d.Id == request.DepartmentId && d.CompanyId == request.CompanyId, ct))
            return BadRequest($"DepartmentId {request.DepartmentId} does not exist under CompanyId {request.CompanyId}.");
        if (!await _db.Statuses.AnyAsync(s => s.Id == request.StatusId, ct))
            return BadRequest($"StatusId {request.StatusId} does not exist.");

        entity.CompanyId = request.CompanyId;
        entity.DepartmentId = request.DepartmentId;
        entity.Name = request.Name;
        entity.Code = request.Code;
        entity.StatusId = request.StatusId;

        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    /// <summary>
    /// Soft-deletes the position: no row is physically removed - StatusId is re-pointed at the
    /// Status row whose Code is "DEL" instead.
    /// </summary>
    [HttpPatch("{id:int}")]
    public async Task<IActionResult> SoftDelete(int id, CancellationToken ct)
    {
        var entity = await _db.Positions.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return NotFound();

        var deletedStatusId = await _db.GetDeletedStatusIdAsync(ct);
        if (deletedStatusId is null)
            return Conflict($"No Status with Code '{AppDbContextExtensions.DeletedStatusCode}' exists. Create one first (POST /api/statuses).");

        entity.StatusId = deletedStatusId.Value;
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }
}
