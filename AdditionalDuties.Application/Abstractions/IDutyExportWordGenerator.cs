using AdditionalDuties.Domain.Models;

namespace AdditionalDuties.Application.Abstractions;

public interface IDutyExportWordGenerator
{
	Task<byte[]> GenerateAsync(IEnumerable<Duty> duties, DateOnly reportDate, CancellationToken ct = default);
}
