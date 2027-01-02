using CheckEngine.API.Data;
using CheckEngine.API.Services;
using CheckEngine.Shared.Services;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Włącza standardowy format błędu w JSON (ProblemDetails). Korzysta z niego UseExceptionHandler.
builder.Services.AddProblemDetails();

// Podłącza DataContext do bazy. Adres bazy jest w appsettings.Development.json.
builder.Services.AddDbContext<DataContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Singleton: jeden zegar na całe działanie API. Niczego nie pamięta, więc może być wspólny.
builder.Services.AddSingleton<IClock, SystemClock>();

// Scoped: jedna instancja każdego serwisu na jedno żądanie HTTP, tak samo jak DataContext.
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<IVehicleService, VehicleService>();
builder.Services.AddScoped<IRepairTaskService, RepairTaskService>();
builder.Services.AddScoped<IRepairOrderService, RepairOrderService>();

var app = builder.Build();

// Łapie każdy nieprzewidziany wyjątek, zapisuje go w logu i odsyła 500 bez szczegółów.
// Musi być pierwszy, bo łapie tylko błędy z kroków, które są po nim.
app.UseExceptionHandler();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    // Panel do testowania API pod adresem /scalar.
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
