using AdditionalDuties.Application.DTOs;
using AdditionalDuties.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace AdditionalDuties.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DutyTypesController : ControllerBase
{
	private readonly DutyTypeService _dutyTypeService;

	public DutyTypesController(DutyTypeService dutyTypeService)
	{
		_dutyTypeService = dutyTypeService;
	}

	// GET: api/dutytypes
	[HttpGet]
	public async Task<ActionResult<IEnumerable<DutyTypeResponse>>> GetAll(CancellationToken ct)
	{
		var dutyTypes = await _dutyTypeService.GetAllAsync(ct);
		return Ok(dutyTypes);
	}

	// GET: api/dutytypes/{id}
	[HttpGet("{id:guid}")]
	public async Task<ActionResult<DutyTypeResponse>> GetById(Guid id, CancellationToken ct)
	{
		var dutyType = await _dutyTypeService.GetByIdAsync(id, ct);
		if (dutyType is null)
			return NotFound();

		return Ok(dutyType);
	}

	// POST: api/dutytypes
	[HttpPost]
	public async Task<ActionResult> Create([FromBody] CreateDutyTypeRequest request, CancellationToken ct)
	{
		var dutyTypeId = await _dutyTypeService.CreateAsync(request, ct);
		if (dutyTypeId == Guid.Empty)
			return BadRequest("Failed to create duty type.");

		return CreatedAtAction(nameof(GetById), new { id = dutyTypeId }, new { id = dutyTypeId });
	}

	// PUT: api/dutytypes/{id}
	[HttpPut("{id:guid}")]
	public async Task<ActionResult> Update(Guid id, [FromBody] UpdateDutyTypeRequest request, CancellationToken ct)
	{
		var success = await _dutyTypeService.UpdateAsync(id, request, ct);
		if (!success)
			return NotFound();

		return NoContent();
	}

	// DELETE: api/dutytypes/{id}
	[HttpDelete("{id:guid}")]
	public async Task<ActionResult> Delete(Guid id, CancellationToken ct)
	{
		var success = await _dutyTypeService.DeleteAsync(id, ct);
		if (!success)
			return NotFound();

		return NoContent();
	}
}
