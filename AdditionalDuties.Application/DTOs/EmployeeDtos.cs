namespace AdditionalDuties.Application.DTOs;

public record CreateEmployeeRequest(
  string FirstName,
  string LastName,
  string? Patronymic,
  decimal Salary
);

public record UpdateEmployeeRequest(
  string FirstName,
  string LastName,
  string? Patronymic,
  decimal Salary
);

public record EmployeeResponse(
  Guid EmployeeId,
  string FirstName,
  string LastName,
  string? Patronymic,
  decimal Salary
);