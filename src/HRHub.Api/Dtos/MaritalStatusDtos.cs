namespace HRHub.Api.Dtos;

public record MaritalStatusDto(
    int Id,
    string Name,
    string Code,
    int StatusId,
    string? StatusName,
    string CreatedBy,
    DateTime CreatedDate,
    string? ModifiedBy,
    DateTime? ModifiedDate);

public record UpsertMaritalStatusRequest(string Name, string Code, int StatusId);
