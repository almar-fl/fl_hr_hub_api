using HRHub.Domain.Common;

namespace HRHub.Domain.Entities;

public class Employee : AuditableEntity
{
    /// <summary>Globally-unique external reference for this employee (e.g. for integrations/URLs).</summary>
    public Guid ObjectId { get; set; } = Guid.NewGuid();

    /// <summary>Business employee number/code (e.g. "EMP-00123"), distinct from the internal Id.</summary>
    public string EmployeeId { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string? MiddleName { get; set; }

    public int? TitleId { get; set; }
    public Title? Title { get; set; }

    public int? SuffixId { get; set; }
    public Suffix? Suffix { get; set; }

    public string? Nickname { get; set; }

    public bool IsAdmin { get; set; }

    public int StatusId { get; set; }
    public Status Status { get; set; } = null!;

    // 1:1 extension tables
    public EmployeePersonal? EmployeePersonal { get; set; }
    public EmployeeGovernment? EmployeeGovernment { get; set; }
    public EmployeeCompany? EmployeeCompany { get; set; }

    // Other employees whose immediate head (EmployeeCompany.AssignedTo) is this employee
    public ICollection<EmployeeCompany> DirectReports { get; set; } = new List<EmployeeCompany>();
}
