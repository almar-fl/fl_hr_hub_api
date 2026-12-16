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
public class CompaniesController : ControllerBase
{
    private readonly AppDbContext _db;

    public CompaniesController(AppDbContext db) => _db = db;

    private static CompanyDto ToDto(Company c) =>
        new(c.Id, c.Name, c.LogoUrl, c.StatusId, c.Status?.Name, c.CreatedBy, c.CreatedDate, c.ModifiedBy, c.ModifiedDate);

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CompanyDto>>> GetAll(CancellationToken ct)
    {
        var items = await _db.Companies.AsNoTracking().Include(x => x.Status).OrderBy(x => x.Name).ToListAsync(ct);
        return Ok(items.Select(ToDto));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CompanyDto>> GetById(int id, CancellationToken ct)
    {
        var item = await _db.Companies.AsNoTracking().Include(x => x.Status).FirstOrDefaultAsync(x => x.Id == id, ct);
        return item is null ? NotFound() : Ok(ToDto(item));
    }

    [HttpPost]
    public async Task<ActionResult<CompanyDto>> Create(UpsertCompanyRequest request, CancellationToken ct)
    {
        if (!await _db.Statuses.AnyAsync(s => s.Id == request.StatusId, ct))
            return BadRequest($"StatusId {request.StatusId} does not exist.");

        var entity = new Company { Name = request.Name, LogoUrl = request.LogoUrl, StatusId = request.StatusId };
        _db.Companies.Add(entity);
        await _db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, ToDto(entity));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpsertCompanyRequest request, CancellationToken ct)
    {
        var entity = await _db.Companies.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return NotFound();

        if (!await _db.Statuses.AnyAsync(s => s.Id == request.StatusId, ct))
            return BadRequest($"StatusId {request.StatusId} does not exist.");

        entity.Name = request.Name;
        entity.LogoUrl = request.LogoUrl;
        entity.StatusId = request.StatusId;

        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    /// <summary>
    /// Soft-deletes the company: no row is physically removed - StatusId is re-pointed at the
    /// Status row whose Code is "DEL" instead.
    /// </summary>
    [HttpPatch("{id:int}")]
    public async Task<IActionResult> SoftDelete(int id, CancellationToken ct)
    {
        var entity = await _db.Companies.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return NotFound();

        var deletedStatusId = await _db.GetDeletedStatusIdAsync(ct);
        if (deletedStatusId is null)
            return Conflict($"No Status with Code '{AppDbContextExtensions.DeletedStatusCode}' exists. Create one first (POST /api/statuses).");

        entity.StatusId = deletedStatusId.Value;
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }
}
