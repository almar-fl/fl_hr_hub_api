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
public class StatusesController : ControllerBase
{
    private readonly AppDbContext _db;

    public StatusesController(AppDbContext db) => _db = db;

    private static StatusDto ToDto(Status s) =>
        new(s.Id, s.Name, s.Code, s.CreatedBy, s.CreatedDate, s.ModifiedBy, s.ModifiedDate);

    [HttpGet]
    public async Task<ActionResult<IEnumerable<StatusDto>>> GetAll(CancellationToken ct)
    {
        var items = await _db.Statuses.AsNoTracking().OrderBy(x => x.Name).ToListAsync(ct);
        return Ok(items.Select(ToDto));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<StatusDto>> GetById(int id, CancellationToken ct)
    {
        var item = await _db.Statuses.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);
        return item is null ? NotFound() : Ok(ToDto(item));
    }

    [HttpPost]
    public async Task<ActionResult<StatusDto>> Create(UpsertStatusRequest request, CancellationToken ct)
    {
        var entity = new Status { Name = request.Name, Code = request.Code };
        _db.Statuses.Add(entity);
        await _db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, ToDto(entity));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpsertStatusRequest request, CancellationToken ct)
    {
        var entity = await _db.Statuses.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return NotFound();

        entity.Name = request.Name;
        entity.Code = request.Code;

        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    // Status itself has no StatusId to flip to "DEL" (it IS the status lookup table), so this
    // stays a real delete. Consider seeding a non-deletable baseline set of statuses instead.
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var entity = await _db.Statuses.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return NotFound();

        _db.Statuses.Remove(entity);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }
}
