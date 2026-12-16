namespace HRHub.Api.Dtos;

public record SuffixDto(
    int Id,
    string Name,
    string Code,
    int StatusId,
    string? StatusName,
    string CreatedBy,
    DateTime CreatedDate,
    string? ModifiedBy,
    DateTime? ModifiedDate);

public record UpsertSuffixRequest(string Name, string Code, int StatusId);
