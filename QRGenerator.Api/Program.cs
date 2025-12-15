using QRGenerator.Api.Services;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

// MVC Services
builder.Services.AddControllersWithViews()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.WriteIndented = true;
    });

// Repository
builder.Services.AddSingleton<IAssetRepository, AssetRepository>();

// API Services (Swagger için)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Kurumsal Varlık Yönetimi API",
        Version = "v1",
        Description = "Kurumsal varlık yönetimi ve QR kod üretme sistemi.",
        Contact = new Microsoft.OpenApi.Models.OpenApiContact
        {
            Name = "Kurumsal Varlık Yönetimi"
        }
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Asset}/{action=Index}/{id?}");

app.MapControllers(); // API endpoints için

app.Run();

