namespace HRHub.Api.Dtos;

public record TitleDto(
    int Id,
    string Name,
    string Code,
    int StatusId,
    string? StatusName,
    string CreatedBy,
    DateTime CreatedDate,
    string? ModifiedBy,
    DateTime? ModifiedDate);

public record UpsertTitleRequest(string Name, string Code, int StatusId);
