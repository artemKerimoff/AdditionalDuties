namespace AdditionalDuties.Application.DTOs;

public record CreateDutyRequest(
	Guid DutyTypeId,
	Guid EmployeeId,
	DateOnly DateStart,
	DateOnly? DateEnd
);

public record ReplaceDutyRequest(
	Guid DutyTypeId,
	Guid EmployeeId,
	DateOnly DateStart,
	DateOnly? DateEnd
);

public record UpdateDutyRequest(
	DateOnly? DateEnd
);

public record DutyResponse(
	Guid DutyTypeId,
	Guid EmployeeId,
	DateOnly DateStart,
	DateOnly? DateEnd
);