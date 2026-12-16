namespace HRHub.Api.Dtos;

public record DepartmentDto(
    int Id,
    int CompanyId,
    string? CompanyName,
    string Name,
    string Code,
    int StatusId,
    string? StatusName,
    string CreatedBy,
    DateTime CreatedDate,
    string? ModifiedBy,
    DateTime? ModifiedDate);

public record UpsertDepartmentRequest(int CompanyId, string Name, string Code, int StatusId);
