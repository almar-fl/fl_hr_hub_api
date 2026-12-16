namespace HRHub.Api.Dtos;

public record CompanyDto(
    int Id,
    string Name,
    string? LogoUrl,
    int StatusId,
    string? StatusName,
    string CreatedBy,
    DateTime CreatedDate,
    string? ModifiedBy,
    DateTime? ModifiedDate);

public record UpsertCompanyRequest(string Name, string? LogoUrl, int StatusId);
