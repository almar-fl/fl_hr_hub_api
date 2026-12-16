namespace HRHub.Api.Dtos;

public record PositionDto(
    int Id,
    int CompanyId,
    string? CompanyName,
    int DepartmentId,
    string? DepartmentName,
    string Name,
    string Code,
    int StatusId,
    string? StatusName,
    string CreatedBy,
    DateTime CreatedDate,
    string? ModifiedBy,
    DateTime? ModifiedDate);

public record UpsertPositionRequest(int CompanyId, int DepartmentId, string Name, string Code, int StatusId);
