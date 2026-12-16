using HRHub.Domain.Common;

namespace HRHub.Domain.Entities;

public class Company : AuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string? LogoUrl { get; set; }

    public int StatusId { get; set; }
    public Status Status { get; set; } = null!;

    public ICollection<Department> Departments { get; set; } = new List<Department>();
    public ICollection<Position> Positions { get; set; } = new List<Position>();
    public ICollection<EmployeeCompany> EmployeeCompanies { get; set; } = new List<EmployeeCompany>();
}
