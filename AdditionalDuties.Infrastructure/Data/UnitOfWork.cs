using AdditionalDuties.Application.Abstractions;

namespace AdditionalDuties.Infrastructure.Data;

public class UnitOfWork : IUnitOfWork
{
	private readonly ApplicationDbContext _dbContext;

	public IEmployeeRepository Employees { get; }
	public IDutyRepository Duties { get; }
	public IDutyTypeRepository DutyTypes { get; }

	public UnitOfWork(
		ApplicationDbContext dbContext,
		IEmployeeRepository employees,
		IDutyRepository duties,
		IDutyTypeRepository dutyTypes)
	{
		_dbContext = dbContext;
		Employees = employees;
		Duties = duties;
		DutyTypes = dutyTypes;
	}

	public async Task<int> SaveChangesAsync(CancellationToken ct = default)
	{
		return await _dbContext.SaveChangesAsync(ct);
	}
}