namespace HRHub.Domain.Common;

/// <summary>
/// Base class for entities that only need an integer primary key
/// (the 1:1 "extension" tables: EmployeePersonal, EmployeeGovernment, EmployeeCompany).
/// </summary>
public abstract class BaseEntity
{
    public int Id { get; set; }
}

/// <summary>
/// Base class for entities that carry the standard audit trail columns
/// (CreatedBy / CreatedDate / ModifiedBy / ModifiedDate) found throughout the
/// source spreadsheet. These are populated automatically by
/// AuditableEntitySaveChangesInterceptor from the authenticated Entra ID user.
/// </summary>
public abstract class AuditableEntity : BaseEntity
{
    /// <summary>Object Id (oid claim) or UPN of the Entra ID user who created the record.</summary>
    public string CreatedBy { get; set; } = string.Empty;

    public DateTime CreatedDate { get; set; }

    /// <summary>Object Id (oid claim) or UPN of the Entra ID user who last modified the record.</summary>
    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }
}
