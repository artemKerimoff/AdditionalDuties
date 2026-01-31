using AdditionalDuties.Application.Abstractions;
using AdditionalDuties.Domain.Models;
using AdditionalDuties.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AdditionalDuties.Infrastructure.Repositories;

public class EmployeeRepository : IEmployeeRepository
{
	private readonly ApplicationDbContext _dbContext;

	public EmployeeRepository(ApplicationDbContext dbContext)
	{
		_dbContext = dbContext;
	}

	public async Task<IEnumerable<Employee>> GetAllAsync(CancellationToken ct = default)
	{
		return await _dbContext.Employees
			.AsNoTracking()
			.OrderBy(e => e.LastName)
			.ThenBy(e => e.FirstName)
			.ToListAsync(ct);
	}

	public async Task<Employee?> GetByIdAsNoTracking(Guid employeeId, CancellationToken ct = default)
	{
		return await _dbContext.Employees
			.AsNoTracking()
			.FirstOrDefaultAsync(e => e.EmployeeId == employeeId, ct);
	}

	public async Task<Employee?> GetByIdForUpdateAsync(Guid employeeId, CancellationToken ct = default)
	{
		return await _dbContext.Employees
			.FirstOrDefaultAsync(e => e.EmployeeId == employeeId, ct);
	}

	public async Task<bool> ExistsAsync(Guid employeeId, CancellationToken ct = default)
	{
		return await _dbContext.Employees
			.AnyAsync(e => e.EmployeeId == employeeId, ct);
	}

	public async Task AddAsync(Employee employee, CancellationToken ct = default)
	{
		await _dbContext.Employees.AddAsync(employee, ct);
	}

	public Task RemoveAsync(Employee employee, CancellationToken ct = default)
	{
		_dbContext.Employees.Remove(employee);
		return Task.CompletedTask;
	}
}