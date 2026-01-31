using AdditionalDuties.Application.Abstractions;
using AdditionalDuties.Domain.Models;
using ClosedXML.Excel;

namespace AdditionalDuties.Application.Services;

public class DutyExportExcelGenerator : IDutyExportExcelGenerator
{
	public Task<byte[]> GenerateAsync(IEnumerable<Duty> duties, DateOnly reportDate, CancellationToken ct = default)
	{
		using var workbook = new XLWorkbook();
		var worksheet = workbook.AddWorksheet("Duties");

		var currentRow = 1;
		worksheet.Cell(currentRow, 1).Value = $"Список дополнительных обязанностей на дату: {reportDate:dd.MM.yyyy}";
		worksheet.Range(currentRow, 1, currentRow, 5).Merge().Style.Font.SetBold();

		// Общие заголовки таблицы
		currentRow += 2; // пустая строка между титулом и заголовком
		worksheet.Cell(currentRow, 1).Value = "доп работа";
		worksheet.Cell(currentRow, 2).Value = "оплата за день";
		worksheet.Cell(currentRow, 3).Value = "дата начала";
		worksheet.Cell(currentRow, 4).Value = "дата окончания";
		worksheet.Cell(currentRow, 5).Value = "итоговая оплата";
		worksheet.Row(currentRow).Style.Font.SetBold();
		currentRow += 2; // строка-пропуск перед данными

		var grouped = duties
			.OrderBy(d => d.Employee?.LastName)
			.ThenBy(d => d.Employee?.FirstName)
			.ThenByDescending(d => d.DateStart)
			.GroupBy(d => d.Employee);

		foreach (var group in grouped)
		{
			if (group.Key is null)
			{
				continue;
			}

			worksheet.Cell(currentRow, 1).Value = $"{GetEmployeeName(group.Key)}";
			worksheet.Range(currentRow, 1, currentRow, 5).Merge();
			worksheet.Row(currentRow).Style.Fill.SetBackgroundColor(XLColor.Yellow);
			worksheet.Row(currentRow).Style.Font.SetBold();
			currentRow++;

			decimal dutiesTotal = 0m;

			foreach (var duty in group)
			{
				var dutyTypeName = duty.DutyType?.Description ?? "";
				var paymentPerDay = duty.DutyType?.PaymentPerDay ?? 0m;
				var end = duty.DateEnd ?? duty.DateStart;
				var days = (end.DayNumber - duty.DateStart.DayNumber) + 1;
				var total = paymentPerDay * days;
				dutiesTotal += total;

				worksheet.Cell(currentRow, 1).Value = dutyTypeName;
				worksheet.Cell(currentRow, 2).Value = paymentPerDay;
				worksheet.Cell(currentRow, 3).Value = duty.DateStart.ToString("dd.MM.yyyy");
				worksheet.Cell(currentRow, 4).Value = end.ToString("dd.MM.yyyy");
				worksheet.Cell(currentRow, 5).Value = total;
				currentRow++;
			}

			worksheet.Cell(currentRow, 1).Value = "Итого";
			worksheet.Cell(currentRow, 1).Style.Font.SetBold();
			worksheet.Range(currentRow, 2, currentRow, 5).Merge();
			worksheet.Cell(currentRow, 2).Value = group.Key.Salary + dutiesTotal;
			worksheet.Cell(currentRow, 2).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);
			worksheet.Row(currentRow).Style.Font.SetBold();
			currentRow += 2;
		}

		worksheet.Columns().AdjustToContents();

		using var stream = new MemoryStream();
		workbook.SaveAs(stream);
		return Task.FromResult(stream.ToArray());
	}

	private static string GetEmployeeName(Employee employee)
	{
		var parts = new[] { employee.LastName, employee.FirstName, employee.Patronymic }
			.Where(p => !string.IsNullOrWhiteSpace(p));
		return string.Join(" ", parts) + $" (оклад: {employee.Salary})";
	}
}
