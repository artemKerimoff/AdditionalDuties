using AdditionalDuties.Application.Abstractions;
using AdditionalDuties.Application.DTOs;
using AdditionalDuties.Domain.Models;

namespace AdditionalDuties.Application.Services;

public class DutyService
{
	private readonly IDutyRepository _dutyRepository;
	private readonly IDutyTypeRepository _dutyTypeRepository;
	private readonly IEmployeeRepository _employeeRepository;
	private readonly IUnitOfWork _unitOfWork;
	private readonly IDutyExportExcelGenerator _excelGenerator;
	private readonly IDutyExportWordGenerator _wordGenerator;

	public DutyService(
		IDutyRepository dutyRepository,
		IDutyTypeRepository dutyTypeRepository,
		IEmployeeRepository employeeRepository,
		IUnitOfWork unitOfWork,
		IDutyExportExcelGenerator excelGenerator,
		IDutyExportWordGenerator wordGenerator)
	{
		_dutyRepository = dutyRepository;
		_dutyTypeRepository = dutyTypeRepository;
		_employeeRepository = employeeRepository;
		_unitOfWork = unitOfWork;
		_excelGenerator = excelGenerator;
		_wordGenerator = wordGenerator;
	}

	public async Task<IEnumerable<DutyResponse>> GetAllAsync(CancellationToken ct = default)
	{
		var duties = await _dutyRepository.GetAllAsync(ct);
		return duties.Select(MapToResponse);
	}

	public async Task<IEnumerable<DutyResponse>> GetFilteredAsync(
		Guid? dutyTypeId,
		Guid? employeeId,
		DateOnly? dateStartFrom,
		DateOnly? dateStartTo,
		DateOnly? dateEndFrom,
		DateOnly? dateEndTo,
		CancellationToken ct = default)
	{
		var duties = await _dutyRepository.GetFilteredAsync(
			dutyTypeId,
			employeeId,
			dateStartFrom,
			dateStartTo,
			dateEndFrom,
			dateEndTo,
			ct);

		return duties.Select(MapToResponse);
	}

	public async Task<DutyResponse?> GetByIdAsync(
		Guid employeeId,
		Guid dutyTypeId,
		DateOnly dateStart,
		CancellationToken ct = default)
	{
		var duty = await _dutyRepository.GetByIdAsNoTracking(employeeId, dutyTypeId, dateStart, ct);
		return duty is null ? null : MapToResponse(duty);
	}

	public async Task<bool> CreateAsync(CreateDutyRequest request, CancellationToken ct = default)
	{
		// Валидация существования связанных сущностей
		if (!await _employeeRepository.ExistsAsync(request.EmployeeId, ct) ||
			!await _dutyTypeRepository.ExistsAsync(request.DutyTypeId, ct))
		{
			return false;
		}

		if (request.DateEnd.HasValue && request.DateEnd < request.DateStart)
		{
			return false; // Некорректный диапазон дат
		}

		var duty = new Duty
		{
			EmployeeId = request.EmployeeId,
			DutyTypeId = request.DutyTypeId,
			DateStart = request.DateStart,
			DateEnd = request.DateEnd
		};

		await _dutyRepository.AddAsync(duty, ct);
		await _unitOfWork.SaveChangesAsync(ct);
		return true;
	}

	public async Task<bool> UpdateAsync(
		Guid employeeId,
		Guid dutyTypeId,
		DateOnly dateStart,
		UpdateDutyRequest request,
		CancellationToken ct = default)
	{
		var duty = await _dutyRepository.GetByIdForUpdateAsync(employeeId, dutyTypeId, dateStart, ct);
		if (duty is null) return false;

		if (request.DateEnd.HasValue && request.DateEnd < duty.DateStart)
		{
			return false; // Некорректный диапазон дат
		}

		duty.DateEnd = request.DateEnd;

		await _unitOfWork.SaveChangesAsync(ct);
		return true;
	}

	public async Task<bool> ReplaceAsync(
		Guid employeeId,
		Guid dutyTypeId,
		DateOnly dateStart,
		ReplaceDutyRequest request,
		CancellationToken ct = default)
	{
		// Валидация существования связанных сущностей
		if (!await _employeeRepository.ExistsAsync(request.EmployeeId, ct) ||
			!await _dutyTypeRepository.ExistsAsync(request.DutyTypeId, ct))
		{
			return false;
		}

		if (request.DateEnd.HasValue && request.DateEnd < request.DateStart)
		{
			return false; // Некорректный диапазон дат
		}

		var oldDuty = await _dutyRepository.GetByIdForUpdateAsync(employeeId, dutyTypeId, dateStart, ct);
		if (oldDuty is null) return false;

		await _dutyRepository.RemoveAsync(oldDuty, ct);

		var newDuty = new Duty
		{
			EmployeeId = request.EmployeeId,
			DutyTypeId = request.DutyTypeId,
			DateStart = request.DateStart,
			DateEnd = request.DateEnd
		};

		await _dutyRepository.AddAsync(newDuty, ct);
		await _unitOfWork.SaveChangesAsync(ct);
		return true;
	}

	public async Task<bool> DeleteAsync(
		Guid employeeId,
		Guid dutyTypeId,
		DateOnly dateStart,
		CancellationToken ct = default)
	{
		var duty = await _dutyRepository.GetByIdForUpdateAsync(employeeId, dutyTypeId, dateStart, ct);
		if (duty is null) return false;

		await _dutyRepository.RemoveAsync(duty, ct);
		await _unitOfWork.SaveChangesAsync(ct);
		return true;
	}

	public async Task<byte[]> ExportExcelAsync(
		Guid? dutyTypeId,
		Guid? employeeId,
		DateOnly? dateStartFrom,
		DateOnly? dateStartTo,
		DateOnly? dateEndFrom,
		DateOnly? dateEndTo,
		CancellationToken ct = default)
	{
		var duties = await _dutyRepository.GetFilteredAsync(
			dutyTypeId,
			employeeId,
			dateStartFrom,
			dateStartTo,
			dateEndFrom,
			dateEndTo,
			ct);

		var reportDate = DateOnly.FromDateTime(DateTime.UtcNow);
		return await _excelGenerator.GenerateAsync(duties, reportDate, ct);
	}

	public async Task<byte[]> ExportWordAsync(
		Guid? dutyTypeId,
		Guid? employeeId,
		DateOnly? dateStartFrom,
		DateOnly? dateStartTo,
		DateOnly? dateEndFrom,
		DateOnly? dateEndTo,
		CancellationToken ct = default)
	{
		var duties = await _dutyRepository.GetFilteredAsync(
			dutyTypeId,
			employeeId,
			dateStartFrom,
			dateStartTo,
			dateEndFrom,
			dateEndTo,
			ct);

		var reportDate = DateOnly.FromDateTime(DateTime.UtcNow);
		return await _wordGenerator.GenerateAsync(duties, reportDate, ct);
	}

	private static DutyResponse MapToResponse(Duty d) =>
		new DutyResponse(
			d.DutyTypeId,
			d.EmployeeId,
			d.DateStart,
			d.DateEnd
		);
}