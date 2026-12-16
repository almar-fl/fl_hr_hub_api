namespace HRHub.Api.Dtos;

public record StatusDto(
    int Id,
    string Name,
    string Code,
    string CreatedBy,
    DateTime CreatedDate,
    string? ModifiedBy,
    DateTime? ModifiedDate);

public record UpsertStatusRequest(string Name, string Code);
