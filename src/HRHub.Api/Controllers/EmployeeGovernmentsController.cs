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
public class EmployeeGovernmentsController : ControllerBase
{
    private readonly AppDbContext _db;

    public EmployeeGovernmentsController(AppDbContext db) => _db = db;

    private static EmployeeGovernmentDto ToDto(EmployeeGovernment g) =>
        new(g.Id, g.EmployeeId, g.Tax, g.SSS, g.PagIbig, g.PhilHealth);

    [HttpGet]
    public async Task<ActionResult<IEnumerable<EmployeeGovernmentDto>>> GetAll(CancellationToken ct)
    {
        var items = await _db.EmployeeGovernments.AsNoTracking().ToListAsync(ct);
        return Ok(items.Select(ToDto));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<EmployeeGovernmentDto>> GetById(int id, CancellationToken ct)
    {
        var item = await _db.EmployeeGovernments.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);
        return item is null ? NotFound() : Ok(ToDto(item));
    }

    [HttpGet("by-employee/{employeeId:int}")]
    public async Task<ActionResult<EmployeeGovernmentDto>> GetByEmployeeId(int employeeId, CancellationToken ct)
    {
        var item = await _db.EmployeeGovernments.AsNoTracking().FirstOrDefaultAsync(x => x.EmployeeId == employeeId, ct);
        return item is null ? NotFound() : Ok(ToDto(item));
    }

    [HttpPost]
    public async Task<ActionResult<EmployeeGovernmentDto>> Create(UpsertEmployeeGovernmentRequest request, CancellationToken ct)
    {
        if (!await _db.Employees.AnyAsync(e => e.Id == request.EmployeeId, ct))
            return BadRequest($"EmployeeId {request.EmployeeId} does not exist.");
        if (await _db.EmployeeGovernments.AnyAsync(g => g.EmployeeId == request.EmployeeId, ct))
            return Conflict($"Employee {request.EmployeeId} already has a government details record.");

        var entity = new EmployeeGovernment
        {
            EmployeeId = request.EmployeeId,
            Tax = request.Tax,
            SSS = request.SSS,
            PagIbig = request.PagIbig,
            PhilHealth = request.PhilHealth
        };
        _db.EmployeeGovernments.Add(entity);
        await _db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, ToDto(entity));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpsertEmployeeGovernmentRequest request, CancellationToken ct)
    {
        var entity = await _db.EmployeeGovernments.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return NotFound();

        entity.Tax = request.Tax;
        entity.SSS = request.SSS;
        entity.PagIbig = request.PagIbig;
        entity.PhilHealth = request.PhilHealth;

        await _db.SaveChangesAsync(ct);
        return NoContent();
    }
}
