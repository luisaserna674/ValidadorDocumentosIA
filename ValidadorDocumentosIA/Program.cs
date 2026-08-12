using Microsoft.EntityFrameworkCore;
using ValidadorDocumentosIA.Data;
using ValidadorDocumentosIA.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// Base de datos
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Opciones desde User Secrets / appsettings
builder.Services.Configure<AzureDocIntelligenceOptions>(
    builder.Configuration.GetSection("AzureDocIntelligence"));
builder.Services.Configure<AzureOpenAIOptions>(
    builder.Configuration.GetSection("AzureOpenAI"));

// Servicios de la app
builder.Services.AddScoped<IOcrService, AzureDocIntelligenceService>();
builder.Services.AddScoped<IValidacionLlmService, AzureOpenAIValidacionService>();
builder.Services.AddScoped<ValidacionOrquestadorService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Personas}/{action=Index}/{id?}");

app.Run();