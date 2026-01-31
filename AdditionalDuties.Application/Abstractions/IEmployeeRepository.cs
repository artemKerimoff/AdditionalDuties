using AdditionalDuties.Domain.Models;

namespace AdditionalDuties.Application.Abstractions;

public interface IEmployeeRepository
{
	Task<IEnumerable<Employee>> GetAllAsync(CancellationToken ct = default);
	Task<Employee?> GetByIdAsNoTracking(Guid employeeId, CancellationToken ct = default);
	Task<Employee?> GetByIdForUpdateAsync(Guid employeeId, CancellationToken ct = default);
	Task<bool> ExistsAsync(Guid employeeId, CancellationToken ct = default);
	Task AddAsync(Employee employee, CancellationToken ct = default);
	Task RemoveAsync(Employee employee, CancellationToken ct = default);
}

