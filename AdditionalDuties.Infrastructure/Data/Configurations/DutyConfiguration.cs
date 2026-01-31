using AdditionalDuties.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AdditionalDuties.Infrastructure.Data.Configurations;

public class DutyConfiguration : IEntityTypeConfiguration<Duty>
{
	public void Configure(EntityTypeBuilder<Duty> builder)
	{
		builder.HasKey(d => new { d.EmployeeId, d.DutyTypeId, d.DateStart });

		builder.Property(d => d.DateStart)
			.IsRequired();

		builder.Property(d => d.DateEnd)
			.IsRequired(false);

		builder.HasOne(d => d.Employee)
			.WithMany(e => e.Works)
			.HasForeignKey(d => d.EmployeeId)
			.OnDelete(DeleteBehavior.Cascade);

		builder.HasOne(d => d.DutyType)
			.WithMany(dt => dt.Duties)
			.HasForeignKey(d => d.DutyTypeId)
			.OnDelete(DeleteBehavior.Cascade);
	}
}