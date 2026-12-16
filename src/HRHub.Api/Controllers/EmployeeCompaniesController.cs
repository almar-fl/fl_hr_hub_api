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
public class EmployeeCompaniesController : ControllerBase
{
    private readonly AppDbContext _db;

    public EmployeeCompaniesController(AppDbContext db) => _db = db;

    private static EmployeeCompanyDto ToDto(EmployeeCompany c) =>
        new(c.Id, c.EmployeeId, c.CompanyId, c.Company?.Name, c.DepartmentId, c.Department?.Name,
            c.PositionId, c.Position?.Name, c.HireDate, c.RegularDate, c.ResignDate,
            c.AssignedTo, c.AssignedToEmployee is null ? null : $"{c.AssignedToEmployee.FirstName} {c.AssignedToEmployee.LastName}");

    [HttpGet]
    public async Task<ActionResult<IEnumerable<EmployeeCompanyDto>>> GetAll(CancellationToken ct)
    {
        var items = await _db.EmployeeCompanies.AsNoTracking()
            .Include(x => x.Company)
            .Include(x => x.Department)
            .Include(x => x.Position)
            .Include(x => x.AssignedToEmployee)
            .ToListAsync(ct);
        return Ok(items.Select(ToDto));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<EmployeeCompanyDto>> GetById(int id, CancellationToken ct)
    {
        var item = await _db.EmployeeCompanies.AsNoTracking()
            .Include(x => x.Company)
            .Include(x => x.Department)
            .Include(x => x.Position)
            .Include(x => x.AssignedToEmployee)
            .FirstOrDefaultAsync(x => x.Id == id, ct);
        return item is null ? NotFound() : Ok(ToDto(item));
    }

    [HttpGet("by-employee/{employeeId:int}")]
    public async Task<ActionResult<EmployeeCompanyDto>> GetByEmployeeId(int employeeId, CancellationToken ct)
    {
        var item = await _db.EmployeeCompanies.AsNoTracking()
            .Include(x => x.Company)
            .Include(x => x.Department)
            .Include(x => x.Position)
            .Include(x => x.AssignedToEmployee)
            .FirstOrDefaultAsync(x => x.EmployeeId == employeeId, ct);
        return item is null ? NotFound() : Ok(ToDto(item));
    }

    /// <summary>Direct reports (employees whose immediate head is this employee).</summary>
    [HttpGet("direct-reports/{employeeId:int}")]
    public async Task<ActionResult<IEnumerable<EmployeeCompanyDto>>> GetDirectReports(int employeeId, CancellationToken ct)
    {
        var items = await _db.EmployeeCompanies.AsNoTracking()
            .Include(x => x.Company)
            .Include(x => x.Department)
            .Include(x => x.Position)
            .Include(x => x.AssignedToEmployee)
            .Where(x => x.AssignedTo == employeeId)
            .ToListAsync(ct);
        return Ok(items.Select(ToDto));
    }

    [HttpPost]
    public async Task<ActionResult<EmployeeCompanyDto>> Create(UpsertEmployeeCompanyRequest request, CancellationToken ct)
    {
        var validation = await ValidateAsync(request, excludeId: null, ct);
        if (validation is not null) return validation;

        var entity = new EmployeeCompany
        {
            EmployeeId = request.EmployeeId,
            CompanyId = request.CompanyId,
            DepartmentId = request.DepartmentId,
            PositionId = request.PositionId,
            HireDate = request.HireDate,
            RegularDate = request.RegularDate,
            ResignDate = request.ResignDate,
            AssignedTo = request.AssignedTo
        };
        _db.EmployeeCompanies.Add(entity);
        await _db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, ToDto(entity));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpsertEmployeeCompanyRequest request, CancellationToken ct)
    {
        var entity = await _db.EmployeeCompanies.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return NotFound();

        var validation = await ValidateAsync(request, excludeId: id, ct);
        if (validation is not null) return validation;

        if (request.AssignedTo == id)
            return BadRequest("An employee cannot be assigned as their own immediate head.");

        entity.CompanyId = request.CompanyId;
        entity.DepartmentId = request.DepartmentId;
        entity.PositionId = request.PositionId;
        entity.HireDate = request.HireDate;
        entity.RegularDate = request.RegularDate;
        entity.ResignDate = request.ResignDate;
        entity.AssignedTo = request.AssignedTo;

        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    private async Task<ActionResult?> ValidateAsync(UpsertEmployeeCompanyRequest request, int? excludeId, CancellationToken ct)
    {
        if (!await _db.Employees.AnyAsync(e => e.Id == request.EmployeeId, ct))
            return BadRequest($"EmployeeId {request.EmployeeId} does not exist.");

        var alreadyHasRecord = await _db.EmployeeCompanies
            .AnyAsync(c => c.EmployeeId == request.EmployeeId && (excludeId == null || c.Id != excludeId), ct);
        if (alreadyHasRecord)
            return Conflict($"Employee {request.EmployeeId} already has a company/assignment record.");

        if (!await _db.Companies.AnyAsync(c => c.Id == request.CompanyId, ct))
            return BadRequest($"CompanyId {request.CompanyId} does not exist.");
        if (!await _db.Departments.AnyAsync(d => d.Id == request.DepartmentId && d.CompanyId == request.CompanyId, ct))
            return BadRequest($"DepartmentId {request.DepartmentId} does not exist under CompanyId {request.CompanyId}.");
        if (!await _db.Positions.AnyAsync(p => p.Id == request.PositionId && p.DepartmentId == request.DepartmentId, ct))
            return BadRequest($"PositionId {request.PositionId} does not exist under DepartmentId {request.DepartmentId}.");
        if (request.AssignedTo is not null && !await _db.Employees.AnyAsync(e => e.Id == request.AssignedTo, ct))
            return BadRequest($"AssignedTo (EmployeeId {request.AssignedTo}) does not exist.");

        return null;
    }
}
