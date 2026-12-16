using HRHub.Domain.Common;

namespace HRHub.Domain.Entities;

public class Position : AuditableEntity
{
    public int CompanyId { get; set; }
    public Company Company { get; set; } = null!;

    public int DepartmentId { get; set; }
    public Department Department { get; set; } = null!;

    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;

    public int StatusId { get; set; }
    public Status Status { get; set; } = null!;

    public ICollection<EmployeeCompany> EmployeeCompanies { get; set; } = new List<EmployeeCompany>();
}
