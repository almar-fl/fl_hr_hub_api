using HRHub.Domain.Common;

namespace HRHub.Domain.Entities;

public class Department : AuditableEntity
{
    public int CompanyId { get; set; }
    public Company Company { get; set; } = null!;

    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;

    public int StatusId { get; set; }
    public Status Status { get; set; } = null!;

    public ICollection<Position> Positions { get; set; } = new List<Position>();
    public ICollection<EmployeeCompany> EmployeeCompanies { get; set; } = new List<EmployeeCompany>();
}
