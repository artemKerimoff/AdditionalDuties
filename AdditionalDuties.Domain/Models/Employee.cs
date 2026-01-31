namespace AdditionalDuties.Domain.Models
{
	public class Employee
	{
		public Guid EmployeeId { get; set; } = Guid.NewGuid();
		public string FirstName { get; set; } = null!;
		public string LastName { get; set; } = null!;
		public string? Patronymic { get; set; } = null!;
		public decimal Salary { get; set; }

		public virtual ICollection<Duty> Works { get; set; } = new List<Duty>();
	}
}