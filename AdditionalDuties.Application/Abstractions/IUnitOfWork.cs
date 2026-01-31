namespace AdditionalDuties.Application.Abstractions;

public interface IUnitOfWork
{
	IEmployeeRepository Employees { get; }
	IDutyRepository Duties { get; }
	IDutyTypeRepository DutyTypes { get; }
	Task<int> SaveChangesAsync(CancellationToken ct = default);
}