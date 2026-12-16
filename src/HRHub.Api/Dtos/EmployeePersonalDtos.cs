namespace HRHub.Api.Dtos;

public record EmployeePersonalDto(
    int Id,
    int EmployeeId,
    string? HomeAddress,
    string? OtherAddress,
    string? BusinessAddress,
    string? ProvincialAddress,
    string? EmailContact,
    string? MobileContact,
    string? TelephoneContact,
    int? GenderId,
    string? GenderName,
    DateOnly? BirthDate,
    string? BirthPlace,
    int? MaritalStatusId,
    string? MaritalStatusName);

public record UpsertEmployeePersonalRequest(
    int EmployeeId,
    string? HomeAddress,
    string? OtherAddress,
    string? BusinessAddress,
    string? ProvincialAddress,
    string? EmailContact,
    string? MobileContact,
    string? TelephoneContact,
    int? GenderId,
    DateOnly? BirthDate,
    string? BirthPlace,
    int? MaritalStatusId);
