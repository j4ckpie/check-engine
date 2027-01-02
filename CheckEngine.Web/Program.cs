using CheckEngine.Shared;
using CheckEngine.Shared.Services;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Wczytuje sekcję "AppSettings" z appsettings.json do klasy AppSettings.
builder.Services.Configure<AppSettings>(builder.Configuration.GetSection(AppSettings.SectionName));

// Kto poprosi o interfejs, dostanie klasę, która łączy się z API przez HTTP.
// AddHttpClient rejestruje ją jako Transient i sam podaje jej HttpClient.
builder.Services.AddHttpClient<ICustomerService, CustomerHttpService>(ConfigureApiClient);
builder.Services.AddHttpClient<IVehicleService, VehicleHttpService>(ConfigureApiClient);
builder.Services.AddHttpClient<IRepairTaskService, RepairTaskHttpService>(ConfigureApiClient);
builder.Services.AddHttpClient<IRepairOrderService, RepairOrderHttpService>(ConfigureApiClient);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();

// Ustawia adres API i limit czasu, wspólne dla wszystkich serwisów.
static void ConfigureApiClient(IServiceProvider services, HttpClient httpClient)
{
    var settings = services.GetRequiredService<IOptions<AppSettings>>().Value;

    httpClient.BaseAddress = new Uri(settings.ApiBaseUrl);
    httpClient.Timeout = TimeSpan.FromSeconds(settings.ApiTimeoutSeconds);
}
