using AdditionalDuties.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AdditionalDuties.Infrastructure.Data.Configurations;

public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
	public void Configure(EntityTypeBuilder<Employee> builder)
	{
		builder.HasKey(e => e.EmployeeId);

		builder.Property(e => e.FirstName)
			.IsRequired()
			.HasMaxLength(100);

		builder.Property(e => e.LastName)
			.IsRequired()
			.HasMaxLength(100);

		builder.Property(e => e.Patronymic)
			.HasMaxLength(100);

		builder.Property(e => e.Salary)
			.HasPrecision(18, 2);
	}
}