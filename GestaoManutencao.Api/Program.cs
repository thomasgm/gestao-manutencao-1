using GestaoManutencao.Core.Interfaces;
using GestaoManutencao.Core.Services;
using GestaoManutencao.Infrastructure.Data;
using GestaoManutencao.Infrastructure.Data.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Gestão de Manutenção API", Version = "v1" });
});

// Configure Database - SQL Server
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Dependency Injection
builder.Services.AddScoped<IMaintenanceRequestRepository, MaintenanceRequestRepository>();
builder.Services.AddScoped<IMaintenanceRequestService, MaintenanceRequestService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "GestaoManutencao.Api v1"));
}

app.UseHttpsRedirection();

app.UseDefaultFiles(); // To serve index.html
app.UseStaticFiles(); // To serve static files from wwwroot

app.UseAuthorization();

app.MapControllers();

app.Run();
