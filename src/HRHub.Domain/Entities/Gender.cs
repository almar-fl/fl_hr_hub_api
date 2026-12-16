using HRHub.Domain.Common;

namespace HRHub.Domain.Entities;

/// <summary>Lookup for gender.</summary>
public class Gender : AuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;

    public int StatusId { get; set; }
    public Status Status { get; set; } = null!;

    public ICollection<EmployeePersonal> EmployeePersonals { get; set; } = new List<EmployeePersonal>();
}
