using AdditionalDuties.Domain.Models;

namespace AdditionalDuties.Application.Abstractions;

public interface IDutyTypeRepository
{
	Task<IEnumerable<DutyType>> GetAllAsync(CancellationToken ct = default);
	Task<DutyType?> GetByIdAsNoTracking(Guid dutyTypeId, CancellationToken ct = default);
	Task<DutyType?> GetByIdForUpdateAsync(Guid dutyTypeId, CancellationToken ct = default);
	Task<bool> ExistsAsync(Guid dutyTypeId, CancellationToken ct = default);
	Task AddAsync(DutyType dutyType, CancellationToken ct = default);
	Task RemoveAsync(DutyType dutyType, CancellationToken ct = default);
}