using AdditionalDuties.Application.Abstractions;
using AdditionalDuties.Domain.Models;
using AdditionalDuties.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AdditionalDuties.Infrastructure.Repositories;

public class DutyTypeRepository : IDutyTypeRepository
{
	private readonly ApplicationDbContext _dbContext;

	public DutyTypeRepository(ApplicationDbContext dbContext)
	{
		_dbContext = dbContext;
	}

	public async Task<IEnumerable<DutyType>> GetAllAsync(CancellationToken ct = default)
	{
		return await _dbContext.DutyTypes
			.AsNoTracking()
			.OrderBy(dt => dt.DutyTypeId)
			.ToListAsync(ct);
	}

	public async Task<DutyType?> GetByIdAsNoTracking(Guid dutyTypeId, CancellationToken ct = default)
	{
		return await _dbContext.DutyTypes
			.AsNoTracking()
			.FirstOrDefaultAsync(dt => dt.DutyTypeId == dutyTypeId, ct);
	}

	public async Task<DutyType?> GetByIdForUpdateAsync(Guid dutyTypeId, CancellationToken ct = default)
	{
		return await _dbContext.DutyTypes
			.FirstOrDefaultAsync(dt => dt.DutyTypeId == dutyTypeId, ct);
	}

	public async Task<bool> ExistsAsync(Guid dutyTypeId, CancellationToken ct = default)
	{
		return await _dbContext.DutyTypes
			.AnyAsync(dt => dt.DutyTypeId == dutyTypeId, ct);
	}

	public async Task AddAsync(DutyType dutyType, CancellationToken ct = default)
	{
		await _dbContext.DutyTypes.AddAsync(dutyType, ct);
	}

	public Task RemoveAsync(DutyType dutyType, CancellationToken ct = default)
	{
		_dbContext.DutyTypes.Remove(dutyType);
		return Task.CompletedTask;
	}
}