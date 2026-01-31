namespace AdditionalDuties.Domain.Models
{
	public class DutyType
	{
		public Guid DutyTypeId { get; set; } = Guid.NewGuid();
		public string Description { get; set; } = null!;
		public decimal PaymentPerDay { get; set; }

		public virtual ICollection<Duty> Duties { get; set; } = new List<Duty>();
	}
}