using HRHub.Domain.Common;

namespace HRHub.Domain.Entities;

/// <summary>Personal details extension of Employee (1:1).</summary>
public class EmployeePersonal : BaseEntity
{
    public int EmployeeId { get; set; }
    public Employee Employee { get; set; } = null!;

    public string? HomeAddress { get; set; }
    public string? OtherAddress { get; set; }
    public string? BusinessAddress { get; set; }
    public string? ProvincialAddress { get; set; }

    public string? EmailContact { get; set; }
    public string? MobileContact { get; set; }
    public string? TelephoneContact { get; set; }

    public int? GenderId { get; set; }
    public Gender? Gender { get; set; }

    public DateOnly? BirthDate { get; set; }
    public string? BirthPlace { get; set; }

    public int? MaritalStatusId { get; set; }
    public MaritalStatus? MaritalStatus { get; set; }
}
