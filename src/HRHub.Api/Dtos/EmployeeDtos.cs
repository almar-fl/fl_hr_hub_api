namespace HRHub.Api.Dtos;

public record EmployeeDto(
    int Id,
    Guid ObjectId,
    string EmployeeId,
    string LastName,
    string FirstName,
    string? MiddleName,
    int? TitleId,
    string? TitleName,
    int? SuffixId,
    string? SuffixName,
    string? Nickname,
    bool IsAdmin,
    int StatusId,
    string? StatusName,
    string CreatedBy,
    DateTime CreatedDate,
    string? ModifiedBy,
    DateTime? ModifiedDate);

public record UpsertEmployeeRequest(
    string EmployeeId,
    string LastName,
    string FirstName,
    string? MiddleName,
    int? TitleId,
    int? SuffixId,
    string? Nickname,
    bool IsAdmin,
    int StatusId);
