using Microsoft.EntityFrameworkCore;
using _20251900146_YankelMartinez_WebApiPacientesExamen.Data;
using _20251900146_YankelMartinez_WebApiPacientesExamen.Repositories;
using _20251900146_YankelMartinez_WebApiPacientesExamen.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Entity Framework
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Repository y Services
builder.Services.AddScoped<IPacienteRepository, PacienteRepository>();
builder.Services.AddScoped<PacienteDomainService>();
builder.Services.AddScoped<PacienteAppService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();