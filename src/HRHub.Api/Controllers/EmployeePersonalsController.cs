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
public class EmployeePersonalsController : ControllerBase
{
    private readonly AppDbContext _db;

    public EmployeePersonalsController(AppDbContext db) => _db = db;

    private static EmployeePersonalDto ToDto(EmployeePersonal p) =>
        new(p.Id, p.EmployeeId, p.HomeAddress, p.OtherAddress, p.BusinessAddress, p.ProvincialAddress,
            p.EmailContact, p.MobileContact, p.TelephoneContact,
            p.GenderId, p.Gender?.Name, p.BirthDate, p.BirthPlace,
            p.MaritalStatusId, p.MaritalStatus?.Name);

    [HttpGet]
    public async Task<ActionResult<IEnumerable<EmployeePersonalDto>>> GetAll(CancellationToken ct)
    {
        var items = await _db.EmployeePersonals.AsNoTracking()
            .Include(x => x.Gender)
            .Include(x => x.MaritalStatus)
            .ToListAsync(ct);
        return Ok(items.Select(ToDto));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<EmployeePersonalDto>> GetById(int id, CancellationToken ct)
    {
        var item = await _db.EmployeePersonals.AsNoTracking()
            .Include(x => x.Gender)
            .Include(x => x.MaritalStatus)
            .FirstOrDefaultAsync(x => x.Id == id, ct);
        return item is null ? NotFound() : Ok(ToDto(item));
    }

    [HttpGet("by-employee/{employeeId:int}")]
    public async Task<ActionResult<EmployeePersonalDto>> GetByEmployeeId(int employeeId, CancellationToken ct)
    {
        var item = await _db.EmployeePersonals.AsNoTracking()
            .Include(x => x.Gender)
            .Include(x => x.MaritalStatus)
            .FirstOrDefaultAsync(x => x.EmployeeId == employeeId, ct);
        return item is null ? NotFound() : Ok(ToDto(item));
    }

    [HttpPost]
    public async Task<ActionResult<EmployeePersonalDto>> Create(UpsertEmployeePersonalRequest request, CancellationToken ct)
    {
        if (!await _db.Employees.AnyAsync(e => e.Id == request.EmployeeId, ct))
            return BadRequest($"EmployeeId {request.EmployeeId} does not exist.");
        if (await _db.EmployeePersonals.AnyAsync(p => p.EmployeeId == request.EmployeeId, ct))
            return Conflict($"Employee {request.EmployeeId} already has a personal details record.");
        if (request.GenderId is not null && !await _db.Genders.AnyAsync(g => g.Id == request.GenderId, ct))
            return BadRequest($"GenderId {request.GenderId} does not exist.");
        if (request.MaritalStatusId is not null && !await _db.MaritalStatuses.AnyAsync(m => m.Id == request.MaritalStatusId, ct))
            return BadRequest($"MaritalStatusId {request.MaritalStatusId} does not exist.");

        var entity = new EmployeePersonal
        {
            EmployeeId = request.EmployeeId,
            HomeAddress = request.HomeAddress,
            OtherAddress = request.OtherAddress,
            BusinessAddress = request.BusinessAddress,
            ProvincialAddress = request.ProvincialAddress,
            EmailContact = request.EmailContact,
            MobileContact = request.MobileContact,
            TelephoneContact = request.TelephoneContact,
            GenderId = request.GenderId,
            BirthDate = request.BirthDate,
            BirthPlace = request.BirthPlace,
            MaritalStatusId = request.MaritalStatusId
        };
        _db.EmployeePersonals.Add(entity);
        await _db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, ToDto(entity));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpsertEmployeePersonalRequest request, CancellationToken ct)
    {
        var entity = await _db.EmployeePersonals.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return NotFound();

        if (request.GenderId is not null && !await _db.Genders.AnyAsync(g => g.Id == request.GenderId, ct))
            return BadRequest($"GenderId {request.GenderId} does not exist.");
        if (request.MaritalStatusId is not null && !await _db.MaritalStatuses.AnyAsync(m => m.Id == request.MaritalStatusId, ct))
            return BadRequest($"MaritalStatusId {request.MaritalStatusId} does not exist.");

        entity.HomeAddress = request.HomeAddress;
        entity.OtherAddress = request.OtherAddress;
        entity.BusinessAddress = request.BusinessAddress;
        entity.ProvincialAddress = request.ProvincialAddress;
        entity.EmailContact = request.EmailContact;
        entity.MobileContact = request.MobileContact;
        entity.TelephoneContact = request.TelephoneContact;
        entity.GenderId = request.GenderId;
        entity.BirthDate = request.BirthDate;
        entity.BirthPlace = request.BirthPlace;
        entity.MaritalStatusId = request.MaritalStatusId;

        await _db.SaveChangesAsync(ct);
        return NoContent();
    }
}
