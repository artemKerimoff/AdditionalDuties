namespace AdditionalDuties.Application.DTOs;

public record CreateDutyTypeRequest(
	string Description,
	decimal PaymentPerDay
);

public record UpdateDutyTypeRequest(
	string Description,
	decimal PaymentPerDay
);

public record DutyTypeResponse(
	Guid DutyTypeId,
	string Description,
	decimal PaymentPerDay
);