using HRHub.Domain.Common;

namespace HRHub.Domain.Entities;

/// <summary>Government-issued identifiers extension of Employee (1:1). PH-specific fields (SSS, Pag-Ibig, PhilHealth).</summary>
public class EmployeeGovernment : BaseEntity
{
    public int EmployeeId { get; set; }
    public Employee Employee { get; set; } = null!;

    /// <summary>Tax Identification Number (TIN).</summary>
    public string? Tax { get; set; }

    /// <summary>Social Security System number.</summary>
    public string? SSS { get; set; }

    /// <summary>Home Development Mutual Fund (Pag-IBIG) number.</summary>
    public string? PagIbig { get; set; }

    /// <summary>PhilHealth number.</summary>
    public string? PhilHealth { get; set; }
}
