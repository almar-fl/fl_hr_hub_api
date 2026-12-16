using HRHub.Domain.Common;

namespace HRHub.Domain.Entities;

/// <summary>
/// Generic status lookup (e.g. Active / Inactive) referenced by nearly every
/// other entity in the system via a required StatusId foreign key.
/// </summary>
public class Status : AuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
}
