using AdditionalDuties.Application.Abstractions;
using AdditionalDuties.Application.DTOs;
using AdditionalDuties.Domain.Models;

namespace AdditionalDuties.Application.Services;

public class DutyTypeService
{
	private readonly IDutyTypeRepository _dutyTypeRepository;
	private readonly IUnitOfWork _unitOfWork;

	public DutyTypeService(IDutyTypeRepository dutyTypeRepository, IUnitOfWork unitOfWork)
	{
		_dutyTypeRepository = dutyTypeRepository;
		_unitOfWork = unitOfWork;
	}

	public async Task<IEnumerable<DutyTypeResponse>> GetAllAsync(CancellationToken ct = default)
	{
		var dutyTypes = await _dutyTypeRepository.GetAllAsync(ct);
		return dutyTypes.Select(MapToResponse);
	}

	public async Task<DutyTypeResponse?> GetByIdAsync(Guid dutyTypeId, CancellationToken ct = default)
	{
		var dutyType = await _dutyTypeRepository.GetByIdAsNoTracking(dutyTypeId, ct);
		return dutyType is null ? null : MapToResponse(dutyType);
	}

	public async Task<Guid> CreateAsync(CreateDutyTypeRequest request, CancellationToken ct = default)
	{
		var dutyType = new DutyType
		{
			Description = request.Description,
			PaymentPerDay = request.PaymentPerDay
		};

		await _dutyTypeRepository.AddAsync(dutyType, ct);
		await _unitOfWork.SaveChangesAsync(ct);

		return dutyType.DutyTypeId;
	}

	public async Task<bool> UpdateAsync(Guid dutyTypeId, UpdateDutyTypeRequest request, CancellationToken ct = default)
	{
		var dutyType = await _dutyTypeRepository.GetByIdForUpdateAsync(dutyTypeId, ct);
		if (dutyType is null) return false;

		dutyType.Description = request.Description;
		dutyType.PaymentPerDay = request.PaymentPerDay;

		await _unitOfWork.SaveChangesAsync(ct);
		return true;
	}

	public async Task<bool> DeleteAsync(Guid dutyTypeId, CancellationToken ct = default)
	{
		var dutyType = await _dutyTypeRepository.GetByIdForUpdateAsync(dutyTypeId, ct);
		if (dutyType is null) return false;

		await _dutyTypeRepository.RemoveAsync(dutyType, ct);
		await _unitOfWork.SaveChangesAsync(ct);
		return true;
	}

	private static DutyTypeResponse MapToResponse(DutyType dt) =>
		new DutyTypeResponse(
			dt.DutyTypeId,
			dt.Description,
			dt.PaymentPerDay
		);
}