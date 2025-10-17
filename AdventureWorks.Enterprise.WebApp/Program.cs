using AdventureWorks.Enterprise.WebApp.Components;
using AdventureWorks.Enterprise.WebApp.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Leer configuración de API Settings
var apiSettings = builder.Configuration.GetSection("ApiSettings");
var apiKeySettings = builder.Configuration.GetSection("ApiKeySettings");

// Obtener valores de configuración
var apiBaseUrl = apiSettings["BaseUrl"] ?? "https://localhost:7155/";
var apiKey = apiKeySettings["ApiKey"];

// Validar que la API Key esté configurada
if (string.IsNullOrEmpty(apiKey))
{
    throw new InvalidOperationException("La API Key no está configurada en appsettings.json. Por favor configure 'ApiKeySettings:ApiKey'.");
}

// Register HttpClient and ApiService con autenticación por API Key
builder.Services.AddHttpClient<ApiService>(client =>
{
    // 1. Establecer la dirección base del cliente apuntando a la API
    client.BaseAddress = new Uri(apiBaseUrl);
    
    // 2. Configurar timeout
    client.Timeout = TimeSpan.FromMinutes(5); // Timeout de 5 minutos
    
    // 3. Añadir el encabezado X-API-Key con el valor desde la configuración
    client.DefaultRequestHeaders.Add("X-API-Key", apiKey);
    
    // Configurar headers adicionales para mejorar la compatibilidad
    client.DefaultRequestHeaders.Add("User-Agent", "AdventureWorks.Enterprise.WebApp/1.0");
    client.DefaultRequestHeaders.Add("Accept", "application/json");
});

// Registrar configuraciones como servicios para inyección de dependencias (opcional)
builder.Services.Configure<ApiSettings>(builder.Configuration.GetSection("ApiSettings"));
builder.Services.Configure<ApiKeySettings>(builder.Configuration.GetSection("ApiKeySettings"));

// Logging de configuración (solo en desarrollo)
if (builder.Environment.IsDevelopment())
{
    builder.Services.AddLogging(logging =>
    {
        logging.AddConsole();
        logging.AddDebug();
    });
    
    // Log de configuración (sin mostrar la API Key completa por seguridad)
    var logger = builder.Services.BuildServiceProvider().GetRequiredService<ILogger<Program>>();
    logger.LogInformation("API Base URL configurada: {ApiBaseUrl}", apiBaseUrl);
    logger.LogInformation("API Key configurada: {ApiKeyMask}", 
        string.IsNullOrEmpty(apiKey) ? "NO CONFIGURADA" : $"{apiKey[..Math.Min(4, apiKey.Length)]}****");
}

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();

// Clases de configuración para tipado fuerte (opcional pero recomendado)
public class ApiSettings
{
    public string BaseUrl { get; set; } = string.Empty;
}

public class ApiKeySettings
{
    public string ApiKey { get; set; } = string.Empty;
}
