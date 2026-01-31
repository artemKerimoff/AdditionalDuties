using AdditionalDuties.Application.Abstractions;
using AdditionalDuties.Domain.Models;
using AdditionalDuties.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AdditionalDuties.Infrastructure.Repositories;

public class DutyRepository : IDutyRepository
{
	private readonly ApplicationDbContext _dbContext;

	public DutyRepository(ApplicationDbContext dbContext)
	{
		_dbContext = dbContext;
	}

	public async Task<IEnumerable<Duty>> GetAllAsync(CancellationToken ct = default)
	{
		return await _dbContext.Duties
			.AsNoTracking()
			.Include(d => d.Employee)
			.Include(d => d.DutyType)
			.OrderByDescending(d => d.DateStart)
			.ToListAsync(ct);
	}

	public async Task<IEnumerable<Duty>> GetFilteredAsync(
		Guid? dutyTypeId,
		Guid? employeeId,
		DateOnly? dateStartFrom,
		DateOnly? dateStartTo,
		DateOnly? dateEndFrom,
		DateOnly? dateEndTo,
		CancellationToken ct = default)
	{
		var query = _dbContext.Duties
			.AsNoTracking()
			.Include(d => d.Employee)
			.Include(d => d.DutyType)
			.AsQueryable();

		if (dutyTypeId.HasValue)
		{
			query = query.Where(d => d.DutyTypeId == dutyTypeId.Value);
		}

		if (employeeId.HasValue)
		{
			query = query.Where(d => d.EmployeeId == employeeId.Value);
		}

		if (dateStartFrom.HasValue)
		{
			query = query.Where(d => d.DateStart >= dateStartFrom.Value);
		}

		if (dateStartTo.HasValue)
		{
			query = query.Where(d => d.DateStart <= dateStartTo.Value);
		}

		if (dateEndFrom.HasValue)
		{
			query = query.Where(d => (d.DateEnd ?? d.DateStart) >= dateEndFrom.Value);
		}

		if (dateEndTo.HasValue)
		{
			query = query.Where(d => (d.DateEnd ?? d.DateStart) <= dateEndTo.Value);
		}

		return await query
			.OrderByDescending(d => d.DateStart)
			.ThenBy(d => d.Employee.LastName)
			.ToListAsync(ct);
	}

	public async Task<Duty?> GetByIdAsNoTracking(
		Guid employeeId,
		Guid dutyTypeId,
		DateOnly dateStart,
		CancellationToken ct = default
	)
	{
		return await _dbContext.Duties
			.AsNoTracking()
			.FirstOrDefaultAsync(d =>
				d.EmployeeId == employeeId &&
				d.DutyTypeId == dutyTypeId &&
				d.DateStart == dateStart,
				ct);
	}

	public async Task<Duty?> GetByIdForUpdateAsync(
		Guid employeeId,
		Guid dutyTypeId,
		DateOnly dateStart,
		CancellationToken ct = default
	)
	{
		return await _dbContext.Duties
			.FirstOrDefaultAsync(d =>
				d.EmployeeId == employeeId &&
				d.DutyTypeId == dutyTypeId &&
				d.DateStart == dateStart,
				ct);
	}

	public async Task AddAsync(Duty duty, CancellationToken ct = default)
	{
		await _dbContext.Duties.AddAsync(duty, ct);
	}

	public Task RemoveAsync(Duty duty, CancellationToken ct = default)
	{
		_dbContext.Duties.Remove(duty);
		return Task.CompletedTask;
	}
}