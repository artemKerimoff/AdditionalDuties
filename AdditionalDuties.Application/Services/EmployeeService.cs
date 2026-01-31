using AdditionalDuties.Application.Abstractions;
using AdditionalDuties.Application.DTOs;
using AdditionalDuties.Domain.Models;

namespace AdditionalDuties.Application.Services;

public class EmployeeService
{
	private readonly IEmployeeRepository _employeeRepository;
	private readonly IUnitOfWork _unitOfWork;

	public EmployeeService(IEmployeeRepository employeeRepository, IUnitOfWork unitOfWork)
	{
		_employeeRepository = employeeRepository;
		_unitOfWork = unitOfWork;
	}

	public async Task<IEnumerable<EmployeeResponse>> GetAllAsync(CancellationToken ct = default)
	{
		var employees = await _employeeRepository.GetAllAsync(ct);
		return employees.Select(MapToResponse);
	}

	public async Task<EmployeeResponse?> GetByIdAsync(Guid employeeId, CancellationToken ct = default)
	{
		var employee = await _employeeRepository.GetByIdAsNoTracking(employeeId, ct);
		return employee is null ? null : MapToResponse(employee);
	}

	public async Task<Guid> CreateAsync(CreateEmployeeRequest request, CancellationToken ct = default)
	{
		var employee = new Employee
		{
			FirstName = request.FirstName,
			LastName = request.LastName,
			Patronymic = request.Patronymic,
			Salary = request.Salary
		};

		await _employeeRepository.AddAsync(employee, ct);
		await _unitOfWork.SaveChangesAsync(ct);
		
		return employee.EmployeeId;
	}

	public async Task<bool> UpdateAsync(Guid employeeId, UpdateEmployeeRequest request, CancellationToken ct = default)
	{
		var employee = await _employeeRepository.GetByIdForUpdateAsync(employeeId, ct);
		if (employee is null) return false;

		employee.FirstName = request.FirstName;
		employee.LastName = request.LastName;
		employee.Patronymic = request.Patronymic;
		employee.Salary = request.Salary;

		await _unitOfWork.SaveChangesAsync(ct);
		return true;
	}
	
	public async Task<bool> DeleteAsync(Guid employeeId, CancellationToken ct = default)
	{
		var employee = await _employeeRepository.GetByIdForUpdateAsync(employeeId, ct);
		if (employee is null) return false;

		await _employeeRepository.RemoveAsync(employee, ct);
		await _unitOfWork.SaveChangesAsync(ct);
		return true;
	}

	private static EmployeeResponse MapToResponse(Employee e) => 
		new EmployeeResponse(
			e.EmployeeId,
			e.FirstName,
			e.LastName,
			e.Patronymic,
			e.Salary
		);
}