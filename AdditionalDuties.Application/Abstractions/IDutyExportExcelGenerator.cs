using AdditionalDuties.Domain.Models;

namespace AdditionalDuties.Application.Abstractions;

public interface IDutyExportExcelGenerator
{
	Task<byte[]> GenerateAsync(IEnumerable<Duty> duties, DateOnly reportDate, CancellationToken ct = default);
}
