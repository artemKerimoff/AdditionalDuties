using AdditionalDuties.Domain.Models;

namespace AdditionalDuties.Application.Abstractions;

public interface IDutyRepository
{
	Task<IEnumerable<Duty>> GetAllAsync(CancellationToken ct = default);
	Task<IEnumerable<Duty>> GetFilteredAsync(
		Guid? dutyTypeId,
		Guid? employeeId,
		DateOnly? dateStartFrom,
		DateOnly? dateStartTo,
		DateOnly? dateEndFrom,
		DateOnly? dateEndTo,
		CancellationToken ct = default);
	Task<Duty?> GetByIdAsNoTracking(Guid employeeId, Guid dutyTypeId, DateOnly dateStart, CancellationToken ct = default);
	Task<Duty?> GetByIdForUpdateAsync(Guid employeeId, Guid dutyTypeId, DateOnly dateStart, CancellationToken ct = default);
	Task AddAsync(Duty duty, CancellationToken ct = default);
	Task RemoveAsync(Duty duty, CancellationToken ct = default);
}