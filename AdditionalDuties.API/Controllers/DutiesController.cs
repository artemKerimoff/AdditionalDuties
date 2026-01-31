using AdditionalDuties.Application.DTOs;
using AdditionalDuties.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace AdditionalDuties.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DutiesController : ControllerBase
{
	private readonly DutyService _dutyService;

	public DutiesController(DutyService dutyService)
	{
		_dutyService = dutyService;
	}

	// GET: api/duties
	[HttpGet]
	public async Task<ActionResult<IEnumerable<DutyResponse>>> GetAll(CancellationToken ct)
	{
		var duties = await _dutyService.GetAllAsync(ct);
		return Ok(duties);
	}

	// GET: api/duties/filter
	[HttpGet("filter")]
	public async Task<ActionResult<IEnumerable<DutyResponse>>> GetFiltered(
		[FromQuery] Guid? dutyTypeId,
		[FromQuery] Guid? employeeId,
		[FromQuery] DateOnly? dateStartFrom,
		[FromQuery] DateOnly? dateStartTo,
		[FromQuery] DateOnly? dateEndFrom,
		[FromQuery] DateOnly? dateEndTo,
		CancellationToken ct)
	{
		var duties = await _dutyService.GetFilteredAsync(
			dutyTypeId,
			employeeId,
			dateStartFrom,
			dateStartTo,
			dateEndFrom,
			dateEndTo,
			ct);

		return Ok(duties);
	}

	// GET: api/duties/{employeeId}/{dutyTypeId}/{dateStart}
	[HttpGet("{employeeId:guid}/{dutyTypeId:guid}/{dateStart}")]
	public async Task<ActionResult<DutyResponse>> GetById(
		Guid employeeId,
		Guid dutyTypeId,
		DateOnly dateStart,
		CancellationToken ct)
	{
		var duty = await _dutyService.GetByIdAsync(employeeId, dutyTypeId, dateStart, ct);
		if (duty is null)
			return NotFound();

		return Ok(duty);
	}

	// POST: api/duties
	[HttpPost]
	public async Task<ActionResult> Create([FromBody] CreateDutyRequest request, CancellationToken ct)
	{
		var success = await _dutyService.CreateAsync(request, ct);
		if (!success)
			return BadRequest("Failed to create duty.");

		return CreatedAtAction(
			nameof(GetById),
			new { request.EmployeeId, request.DutyTypeId, request.DateStart },
			request);
	}

	// PUT: api/duties/{employeeId}/{dutyTypeId}/{dateStart}
	[HttpPut("{employeeId:guid}/{dutyTypeId:guid}/{dateStart}")]
	public async Task<ActionResult> Update(
		Guid employeeId,
		Guid dutyTypeId,
		DateOnly dateStart,
		[FromBody] UpdateDutyRequest request,
		CancellationToken ct)
	{
		var success = await _dutyService.UpdateAsync(employeeId, dutyTypeId, dateStart, request, ct);
		if (!success)
			return NotFound("Duty not found or failed to update.");

		return NoContent();
	}

	// PUT: api/duties/{employeeId}/{dutyTypeId}/{dateStart}/replace
	[HttpPut("{employeeId:guid}/{dutyTypeId:guid}/{dateStart}/replace")]
	public async Task<ActionResult> Replace(
		Guid employeeId,
		Guid dutyTypeId,
		DateOnly dateStart,
		[FromBody] ReplaceDutyRequest request,
		CancellationToken ct)
	{
		var success = await _dutyService.ReplaceAsync(employeeId, dutyTypeId, dateStart, request, ct);
		if (!success)
			return NotFound("Duty not found or failed to update.");

		return NoContent();
	}

	// DELETE: api/duties/{employeeId}/{dutyTypeId}/{dateStart}
	[HttpDelete("{employeeId:guid}/{dutyTypeId:guid}/{dateStart}")]
	public async Task<ActionResult> Delete(
		Guid employeeId,
		Guid dutyTypeId,
		DateOnly dateStart,
		CancellationToken ct)
	{
		var success = await _dutyService.DeleteAsync(employeeId, dutyTypeId, dateStart, ct);
		if (!success)
			return NotFound("Duty not found or failed to delete.");

		return NoContent();
	}

	// GET: api/duties/export/excel
	[HttpGet("export/excel")]
	public async Task<IActionResult> ExportExcel(
		[FromQuery] Guid? dutyTypeId,
		[FromQuery] Guid? employeeId,
		[FromQuery] DateOnly? dateStartFrom,
		[FromQuery] DateOnly? dateStartTo,
		[FromQuery] DateOnly? dateEndFrom,
		[FromQuery] DateOnly? dateEndTo,
		CancellationToken ct)
	{
		var bytes = await _dutyService.ExportExcelAsync(
			dutyTypeId,
			employeeId,
			dateStartFrom,
			dateStartTo,
			dateEndFrom,
			dateEndTo,
			ct);

		const string contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
		return File(bytes, contentType, "duties.xlsx");
	}

	// GET: api/duties/export/word
	[HttpGet("export/word")]
	public async Task<IActionResult> ExportWord(
		[FromQuery] Guid? dutyTypeId,
		[FromQuery] Guid? employeeId,
		[FromQuery] DateOnly? dateStartFrom,
		[FromQuery] DateOnly? dateStartTo,
		[FromQuery] DateOnly? dateEndFrom,
		[FromQuery] DateOnly? dateEndTo,
		CancellationToken ct)
	{
		var bytes = await _dutyService.ExportWordAsync(
			dutyTypeId,
			employeeId,
			dateStartFrom,
			dateStartTo,
			dateEndFrom,
			dateEndTo,
			ct);

		const string contentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
		return File(bytes, contentType, "duties.docx");
	}
}