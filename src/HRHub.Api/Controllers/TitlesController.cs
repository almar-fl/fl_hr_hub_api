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
public class TitlesController : ControllerBase
{
    private readonly AppDbContext _db;

    public TitlesController(AppDbContext db) => _db = db;

    private static TitleDto ToDto(Title t) =>
        new(t.Id, t.Name, t.Code, t.StatusId, t.Status?.Name, t.CreatedBy, t.CreatedDate, t.ModifiedBy, t.ModifiedDate);

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TitleDto>>> GetAll(CancellationToken ct)
    {
        var items = await _db.Titles.AsNoTracking().Include(x => x.Status).OrderBy(x => x.Name).ToListAsync(ct);
        return Ok(items.Select(ToDto));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TitleDto>> GetById(int id, CancellationToken ct)
    {
        var item = await _db.Titles.AsNoTracking().Include(x => x.Status).FirstOrDefaultAsync(x => x.Id == id, ct);
        return item is null ? NotFound() : Ok(ToDto(item));
    }

    [HttpPost]
    public async Task<ActionResult<TitleDto>> Create(UpsertTitleRequest request, CancellationToken ct)
    {
        if (!await _db.Statuses.AnyAsync(s => s.Id == request.StatusId, ct))
            return BadRequest($"StatusId {request.StatusId} does not exist.");

        var entity = new Title { Name = request.Name, Code = request.Code, StatusId = request.StatusId };
        _db.Titles.Add(entity);
        await _db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, ToDto(entity));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpsertTitleRequest request, CancellationToken ct)
    {
        var entity = await _db.Titles.FirstOrDefaultAsync(x => x.Id == id, ct);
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
    /// Soft-deletes the title: no row is physically removed - StatusId is re-pointed at the
    /// Status row whose Code is "DEL" instead.
    /// </summary>
    [HttpPatch("{id:int}")]
    public async Task<IActionResult> SoftDelete(int id, CancellationToken ct)
    {
        var entity = await _db.Titles.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return NotFound();

        var deletedStatusId = await _db.GetDeletedStatusIdAsync(ct);
        if (deletedStatusId is null)
            return Conflict($"No Status with Code '{AppDbContextExtensions.DeletedStatusCode}' exists. Create one first (POST /api/statuses).");

        entity.StatusId = deletedStatusId.Value;
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }
}
