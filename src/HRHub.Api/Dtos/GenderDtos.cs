namespace HRHub.Api.Dtos;

public record GenderDto(
    int Id,
    string Name,
    string Code,
    int StatusId,
    string? StatusName,
    string CreatedBy,
    DateTime CreatedDate,
    string? ModifiedBy,
    DateTime? ModifiedDate);

public record UpsertGenderRequest(string Name, string Code, int StatusId);
