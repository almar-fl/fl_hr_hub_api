namespace HRHub.Api.Dtos;

public record EmployeeGovernmentDto(
    int Id,
    int EmployeeId,
    string? Tax,
    string? SSS,
    string? PagIbig,
    string? PhilHealth);

public record UpsertEmployeeGovernmentRequest(
    int EmployeeId,
    string? Tax,
    string? SSS,
    string? PagIbig,
    string? PhilHealth);
