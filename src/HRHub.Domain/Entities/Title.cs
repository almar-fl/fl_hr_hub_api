using HRHub.Domain.Common;

namespace HRHub.Domain.Entities;

/// <summary>Lookup for name titles (Mr., Ms., Dr., Engr., ...).</summary>
public class Title : AuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;

    public int StatusId { get; set; }
    public Status Status { get; set; } = null!;

    public ICollection<Employee> Employees { get; set; } = new List<Employee>();
}
