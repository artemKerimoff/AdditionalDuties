using AdditionalDuties.Application.Abstractions;
using AdditionalDuties.Domain.Models;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace AdditionalDuties.Application.Services;

public class DutyExportWordGenerator : IDutyExportWordGenerator
{
	public Task<byte[]> GenerateAsync(IEnumerable<Duty> duties, DateOnly reportDate, CancellationToken ct = default)
	{
		using var memoryStream = new MemoryStream();
		using var wordDocument = WordprocessingDocument.Create(memoryStream, WordprocessingDocumentType.Document, true);

		var mainPart = wordDocument.AddMainDocumentPart();
		mainPart.Document = new Document(new Body());

		var body = mainPart.Document.Body ?? throw new InvalidOperationException("Body not created");
		body.Append(new Paragraph(new Run(new Text($"Список дополнительных обязанностей на дату: {reportDate:dd.MM.yyyy}"))));

		var table = new Table();
		table.Append(CreateTableProperties());
		table.Append(CreateHeaderRow());

		foreach (var duty in duties)
		{
			var end = duty.DateEnd ?? duty.DateStart;
			table.Append(new TableRow(new List<TableCell>
			{
				CreateCell(duty.DutyType?.Description ?? string.Empty),
				CreateCell(GetEmployeeName(duty.Employee)),
				CreateCell(duty.DateStart.ToString("dd.MM.yyyy")),
				CreateCell(end.ToString("dd.MM.yyyy")),
				CreateCell((duty.DutyType?.PaymentPerDay ?? 0m).ToString()),
			}));
		}

		body.Append(table);
		mainPart.Document.Save();
		wordDocument.Close();

		memoryStream.Position = 0;
		return Task.FromResult(memoryStream.ToArray());
	}

	private static TableProperties CreateTableProperties()
	{
		return new TableProperties(
			new TableBorders(
				new TopBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 6 },
				new BottomBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 6 },
				new LeftBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 6 },
				new RightBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 6 },
				new InsideHorizontalBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 6 },
				new InsideVerticalBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 6 }
			));
	}

	private static TableRow CreateHeaderRow()
	{
		var headers = new[] { "Вид работы", "Сотрудник", "Дата начала", "Дата окончания", "Оплата за день" };
		var cells = headers.Select(text => new TableCell(new Paragraph(new Run(new Text(text)))))
			.ToList();
		return new TableRow(cells);
	}

	private static TableCell CreateCell(string text) => new(new Paragraph(new Run(new Text(text ?? string.Empty))));

	private static string GetEmployeeName(Employee? employee)
	{
		if (employee is null) return string.Empty;
		var parts = new[] { employee.LastName, employee.FirstName, employee.Patronymic }
			.Where(p => !string.IsNullOrWhiteSpace(p));
		return string.Join(" ", parts);
	}
}
