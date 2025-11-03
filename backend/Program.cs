using Microsoft.EntityFrameworkCore;
using ProvaConnectSea.Api.Application.Interfaces;
using ProvaConnectSea.Api.Application.Services;
using ProvaConnectSea.Api.Domain.Interfaces;
using ProvaConnectSea.Api.Infrastructure.Data;
using ProvaConnectSea.Api.Infrastructure.Repositories;
using ProvaConnectSea.Api.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register repositories and services
builder.Services.AddScoped<IManifestoRepository, ManifestoRepository>();
builder.Services.AddScoped<IManifestoService, ManifestoService>();
builder.Services.AddScoped<IEscalaRepository, EscalaRepository>();
builder.Services.AddScoped<IEscalaService, EscalaService>();
builder.Services.AddScoped<IManifestoEscalaRepository, ManifestoEscalaRepository>();
builder.Services.AddScoped<IManifestoEscalaService, ManifestoEscalaService>();

// DbContext - SQLite
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=prova.db";
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy => policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

var app = builder.Build();

// Ensure DB created and seeded
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var db = services.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
    SeedData.Initialize(db, Path.Combine(AppContext.BaseDirectory, "Data", "seed"));
}

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseCors();
app.UseAuthorization();
app.MapControllers();

app.Run();