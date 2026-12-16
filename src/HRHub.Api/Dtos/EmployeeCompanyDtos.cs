namespace HRHub.Api.Dtos;

public record EmployeeCompanyDto(
    int Id,
    int EmployeeId,
    int CompanyId,
    string? CompanyName,
    int DepartmentId,
    string? DepartmentName,
    int PositionId,
    string? PositionName,
    DateOnly HireDate,
    DateOnly? RegularDate,
    DateOnly? ResignDate,
    int? AssignedTo,
    string? AssignedToName);

public record UpsertEmployeeCompanyRequest(
    int EmployeeId,
    int CompanyId,
    int DepartmentId,
    int PositionId,
    DateOnly HireDate,
    DateOnly? RegularDate,
    DateOnly? ResignDate,
    int? AssignedTo);
