using AdditionalDuties.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace AdditionalDuties.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
	public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
		: base(options) { }

	public DbSet<Employee> Employees => Set<Employee>();
	public DbSet<DutyType> DutyTypes => Set<DutyType>();
	public DbSet<Duty> Duties => Set<Duty>();

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		base.OnModelCreating(modelBuilder);
		modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
	}
}