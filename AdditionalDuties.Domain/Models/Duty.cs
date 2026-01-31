namespace AdditionalDuties.Domain.Models
{
	public class Duty
	{
		public Guid DutyTypeId { get; set; }
		public Guid EmployeeId { get; set; }
		public DateOnly DateStart { get; set; }
		public DateOnly? DateEnd { get; set; }

		public virtual Employee Employee { get; set; } = null!;
		public virtual DutyType DutyType { get; set; } = null!;

	}
}