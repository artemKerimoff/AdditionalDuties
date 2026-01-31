using AdditionalDuties.Application.Abstractions;
using AdditionalDuties.Application.Services;
using AdditionalDuties.Infrastructure.Data;
using AdditionalDuties.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Database
builder.Services.AddDbContext<ApplicationDbContext>(options =>
	options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Repositories
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
builder.Services.AddScoped<IDutyTypeRepository, DutyTypeRepository>();
builder.Services.AddScoped<IDutyRepository, DutyRepository>();

// Unit of Work
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Services
builder.Services.AddScoped<EmployeeService>();
builder.Services.AddScoped<DutyTypeService>();
builder.Services.AddScoped<DutyService>();
builder.Services.AddScoped<IDutyExportExcelGenerator, DutyExportExcelGenerator>();
builder.Services.AddScoped<IDutyExportWordGenerator, DutyExportWordGenerator>();

// CORS
builder.Services.AddCors(options =>
{
	options.AddDefaultPolicy(policy =>
	{
		policy.AllowAnyOrigin()
			.AllowAnyHeader()
			.AllowAnyMethod();
	});
});

// Controllers
builder.Services.AddControllers();

// OpenAPI
builder.Services.AddOpenApi();

var app = builder.Build();

// Scalar
if (app.Environment.IsDevelopment())
{
	app.MapOpenApi();
	app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseCors();
app.UseAuthorization();
app.MapControllers();

app.Run();