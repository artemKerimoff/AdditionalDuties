using AdditionalDuties.Application.DTOs;
using AdditionalDuties.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace AdditionalDuties.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployeesController : ControllerBase
{
	private readonly EmployeeService _employeeService;

	public EmployeesController(EmployeeService employeeService)
	{
		_employeeService = employeeService;
	}

	// GET: api/employees
	[HttpGet]
	public async Task<ActionResult<IEnumerable<EmployeeResponse>>> GetAll(CancellationToken ct)
	{
		var employees = await _employeeService.GetAllAsync(ct);
		return Ok(employees);
	}

	// GET: api/employees/{id}
	[HttpGet("{id:guid}")]
	public async Task<ActionResult<EmployeeResponse>> GetById(Guid id, CancellationToken ct)
	{
		var employee = await _employeeService.GetByIdAsync(id, ct);
		if (employee is null)
			return NotFound();

		return Ok(employee);
	}

	// POST: api/employees
	[HttpPost]
	public async Task<ActionResult> Create([FromBody] CreateEmployeeRequest request, CancellationToken ct)
	{
		var employeeId = await _employeeService.CreateAsync(request, ct);
		if (employeeId == Guid.Empty)
			return BadRequest("Failed to create employee.");

		return CreatedAtAction(nameof(GetById), new { id = employeeId }, new { id = employeeId });
	}

	// PUT: api/employees/{id}
	[HttpPut("{id:guid}")]
	public async Task<ActionResult> Update(Guid id, [FromBody] UpdateEmployeeRequest request, CancellationToken ct)
	{
		var success = await _employeeService.UpdateAsync(id, request, ct);
		if (!success)
			return NotFound();

		return NoContent();
	}

	// DELETE: api/employees/{id}
	[HttpDelete("{id:guid}")]
	public async Task<ActionResult> Delete(Guid id, CancellationToken ct)
	{
		var success = await _employeeService.DeleteAsync(id, ct);
		if (!success)
			return NotFound();

		return NoContent();
	}
}