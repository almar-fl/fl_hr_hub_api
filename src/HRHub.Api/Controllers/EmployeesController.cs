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
public class EmployeesController : ControllerBase
{
    private readonly AppDbContext _db;

    public EmployeesController(AppDbContext db) => _db = db;

    private static EmployeeDto ToDto(Employee e) =>
        new(e.Id, e.ObjectId, e.EmployeeId, e.LastName, e.FirstName, e.MiddleName,
            e.TitleId, e.Title?.Name, e.SuffixId, e.Suffix?.Name, e.Nickname, e.IsAdmin,
            e.StatusId, e.Status?.Name, e.CreatedBy, e.CreatedDate, e.ModifiedBy, e.ModifiedDate);

    [HttpGet]
    public async Task<ActionResult<IEnumerable<EmployeeDto>>> GetAll(CancellationToken ct)
    {
        var items = await _db.Employees.AsNoTracking()
            .Include(x => x.Title)
            .Include(x => x.Suffix)
            .Include(x => x.Status)
            .OrderBy(x => x.LastName).ThenBy(x => x.FirstName)
            .ToListAsync(ct);
        return Ok(items.Select(ToDto));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<EmployeeDto>> GetById(int id, CancellationToken ct)
    {
        var item = await _db.Employees.AsNoTracking()
            .Include(x => x.Title)
            .Include(x => x.Suffix)
            .Include(x => x.Status)
            .FirstOrDefaultAsync(x => x.Id == id, ct);
        return item is null ? NotFound() : Ok(ToDto(item));
    }

    [HttpPost]
    public async Task<ActionResult<EmployeeDto>> Create(UpsertEmployeeRequest request, CancellationToken ct)
    {
        if (await _db.Employees.AnyAsync(e => e.EmployeeId == request.EmployeeId, ct))
            return Conflict($"EmployeeId '{request.EmployeeId}' is already in use.");
        if (request.TitleId is not null && !await _db.Titles.AnyAsync(t => t.Id == request.TitleId, ct))
            return BadRequest($"TitleId {request.TitleId} does not exist.");
        if (request.SuffixId is not null && !await _db.Suffixes.AnyAsync(s => s.Id == request.SuffixId, ct))
            return BadRequest($"SuffixId {request.SuffixId} does not exist.");
        if (!await _db.Statuses.AnyAsync(s => s.Id == request.StatusId, ct))
            return BadRequest($"StatusId {request.StatusId} does not exist.");

        var entity = new Employee
        {
            ObjectId = Guid.NewGuid(),
            EmployeeId = request.EmployeeId,
            LastName = request.LastName,
            FirstName = request.FirstName,
            MiddleName = request.MiddleName,
            TitleId = request.TitleId,
            SuffixId = request.SuffixId,
            Nickname = request.Nickname,
            IsAdmin = request.IsAdmin,
            StatusId = request.StatusId
        };
        _db.Employees.Add(entity);
        await _db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, ToDto(entity));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpsertEmployeeRequest request, CancellationToken ct)
    {
        var entity = await _db.Employees.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return NotFound();

        if (await _db.Employees.AnyAsync(e => e.EmployeeId == request.EmployeeId && e.Id != id, ct))
            return Conflict($"EmployeeId '{request.EmployeeId}' is already in use.");
        if (request.TitleId is not null && !await _db.Titles.AnyAsync(t => t.Id == request.TitleId, ct))
            return BadRequest($"TitleId {request.TitleId} does not exist.");
        if (request.SuffixId is not null && !await _db.Suffixes.AnyAsync(s => s.Id == request.SuffixId, ct))
            return BadRequest($"SuffixId {request.SuffixId} does not exist.");
        if (!await _db.Statuses.AnyAsync(s => s.Id == request.StatusId, ct))
            return BadRequest($"StatusId {request.StatusId} does not exist.");

        entity.EmployeeId = request.EmployeeId;
        entity.LastName = request.LastName;
        entity.FirstName = request.FirstName;
        entity.MiddleName = request.MiddleName;
        entity.TitleId = request.TitleId;
        entity.SuffixId = request.SuffixId;
        entity.Nickname = request.Nickname;
        entity.IsAdmin = request.IsAdmin;
        entity.StatusId = request.StatusId;

        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    /// <summary>
    /// Soft-deletes the employee: no row is physically removed - StatusId is re-pointed at the
    /// Status row whose Code is "DEL" instead. EmployeePersonal/EmployeeGovernment/EmployeeCompany
    /// are left as-is (they carry no StatusId of their own - they're reached through this Employee,
    /// so flagging the Employee as deleted is sufficient).
    /// </summary>
    [HttpPatch("{id:int}")]
    public async Task<IActionResult> SoftDelete(int id, CancellationToken ct)
    {
        var entity = await _db.Employees.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return NotFound();

        var deletedStatusId = await _db.GetDeletedStatusIdAsync(ct);
        if (deletedStatusId is null)
            return Conflict($"No Status with Code '{AppDbContextExtensions.DeletedStatusCode}' exists. Create one first (POST /api/statuses).");

        entity.StatusId = deletedStatusId.Value;
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }
}
