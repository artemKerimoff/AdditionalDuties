using AdditionalDuties.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AdditionalDuties.Infrastructure.Data.Configurations;

public class DutyTypeConfiguration : IEntityTypeConfiguration<DutyType>
{
	public void Configure(EntityTypeBuilder<DutyType> builder)
	{
		builder.HasKey(dt => dt.DutyTypeId);

		builder.Property(dt => dt.Description)
			.IsRequired()
			.HasMaxLength(500);

		builder.Property(dt => dt.PaymentPerDay)
			.HasPrecision(18, 2);
	}
}