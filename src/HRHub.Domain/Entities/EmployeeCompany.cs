using HRHub.Domain.Common;

namespace HRHub.Domain.Entities;

/// <summary>Employment / assignment details extension of Employee (1:1).</summary>
public class EmployeeCompany : BaseEntity
{
    public int EmployeeId { get; set; }
    public Employee Employee { get; set; } = null!;

    public int CompanyId { get; set; }
    public Company Company { get; set; } = null!;

    public int DepartmentId { get; set; }
    public Department Department { get; set; } = null!;

    public int PositionId { get; set; }
    public Position Position { get; set; } = null!;

    public DateOnly HireDate { get; set; }
    public DateOnly? RegularDate { get; set; }
    public DateOnly? ResignDate { get; set; }

    /// <summary>Immediate head/supervisor of this employee (self-referencing FK to Employee).</summary>
    public int? AssignedTo { get; set; }
    public Employee? AssignedToEmployee { get; set; }
}
