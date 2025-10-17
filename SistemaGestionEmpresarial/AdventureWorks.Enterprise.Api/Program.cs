using AdventureWorks.Enterprise.Api.Data;
using AdventureWorks.Enterprise.Api.Middleware;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo 
    { 
        Title = "AdventureWorks Enterprise API", 
        Version = "v1",
        Description = "API para el sistema de gestión empresarial AdventureWorks Enterprise"
    });
    
    // Configurar API Key en Swagger
    c.AddSecurityDefinition("ApiKey", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Description = "API Key necesaria para acceder a los endpoints. Usar header: X-API-Key",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
        Name = "X-API-Key",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Scheme = "ApiKeyScheme"
    });
    
    c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "ApiKey"
                },
                Scheme = "ApiKeyScheme",
                Name = "X-API-Key",
                In = Microsoft.OpenApi.Models.ParameterLocation.Header,
            },
            new List<string>()
        }
    });
});

// Get connection string and validate
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrEmpty(connectionString))
{
    throw new InvalidOperationException("La cadena de conexión 'DefaultConnection' no está configurada.");
}

// Validar configuración de API Key
var apiKey = builder.Configuration["ApiKeySettings:ApiKey"];
if (string.IsNullOrEmpty(apiKey))
{
    throw new InvalidOperationException("La API Key no está configurada. Configure 'ApiKeySettings:ApiKey' en appsettings.json");
}

builder.Services.AddLogging(config =>
{
    config.AddConsole();
    config.AddDebug();
    config.SetMinimumLevel(LogLevel.Information);
});

// Register AdventureWorksDbContext with SQL Server (CONFIGURACIÓN SIN REINTENTOS)
builder.Services.AddDbContext<AdventureWorksDbContext>(options =>
{
    try
    {
        options.UseSqlServer(connectionString, sqlOptions =>
        {
            sqlOptions.CommandTimeout(120); // 2 minutos timeout
            // COMENTAR O ELIMINAR LA LÍNEA DE REINTENTOS PARA PERMITIR TRANSACCIONES MANUALES
            // sqlOptions.EnableRetryOnFailure(
            //     maxRetryCount: 5,
            //     maxRetryDelay: TimeSpan.FromSeconds(30),
            //     errorNumbersToAdd: null);
        });
        
        // Solo en desarrollo: habilitar logging detallado
        if (builder.Environment.IsDevelopment())
        {
            options.EnableSensitiveDataLogging(false); // Cambiado a false para seguridad
            options.EnableDetailedErrors(true);
            options.LogTo(Console.WriteLine, LogLevel.Information);
        }
        
        // Configuración adicional para prevenir problemas
        options.EnableServiceProviderCaching(true);
        options.EnableSensitiveDataLogging(false);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error configurando DbContext: {ex.Message}");
        throw;
    }
});

// Add CORS policy for Blazor frontend
builder.Services.AddCors(options =>
{
    options.AddPolicy("BlazorPolicy", policy =>
    {
        policy.WithOrigins("https://localhost:7146", "http://localhost:5014") // URLs del frontend Blazor
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});

var app = builder.Build();

// Verificar conexión a la base de datos al inicio (MEJORADO)
try
{
    using (var scope = app.Services.CreateScope())
    {
        var context = scope.ServiceProvider.GetRequiredService<AdventureWorksDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        
        logger.LogInformation("🔄 Verificando conexión a la base de datos...");
        
        // Intentar conexión con timeout
        var connectionTask = context.Database.CanConnectAsync();
        var canConnect = await connectionTask.WaitAsync(TimeSpan.FromSeconds(10));
        
        if (canConnect)
        {
            logger.LogInformation("✅ Conexión a la base de datos exitosa");
            
            // Verificar algunas tablas clave
            try
            {
                var orderCount = await context.SalesOrderHeaders.CountAsync();
                logger.LogInformation("📊 Base de datos verificada - {OrderCount} órdenes disponibles", orderCount);
            }
            catch (Exception countEx)
            {
                logger.LogWarning("⚠️ Conexión OK pero problemas accediendo datos: {Error}", countEx.Message);
            }
        }
        else
        {
            logger.LogWarning("⚠️ No se pudo conectar a la base de datos");
        }
    }
}
catch (Exception ex)
{
    app.Logger.LogError(ex, "❌ Error crítico verificando la base de datos: {Error}", ex.Message);
    // No lanzar excepción para permitir que la aplicación inicie
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "AdventureWorks API V1");
        c.RoutePrefix = "swagger"; // Swagger en la raíz
        c.DocumentTitle = "AdventureWorks Enterprise API";
    });
}

app.UseHttpsRedirection();

// Enable CORS
app.UseCors("BlazorPolicy");

// ⭐ IMPORTANTE: Usar middleware de validación de API Key
// Debe ir después de CORS pero antes de Authorization
app.UseApiKeyValidation();

app.UseAuthorization();

app.MapControllers();

// Endpoint de salud para monitoreo (excluir de validación de API Key si es necesario)
app.MapGet("/health", async (AdventureWorksDbContext context) =>
{
    try
    {
        var canConnect = await context.Database.CanConnectAsync();
        return Results.Ok(new 
        { 
            Status = canConnect ? "Healthy" : "Unhealthy",
            Timestamp = DateTime.UtcNow,
            Database = canConnect ? "Connected" : "Disconnected",
            ApiSecurity = "API Key Required"
        });
    }
    catch (Exception ex)
    {
        return Results.Problem(
            detail: ex.Message,
            statusCode: 503,
            title: "Database Health Check Failed"
        );
    }
});

// Log de configuración de seguridad
app.Logger.LogInformation("🔐 API Key validation habilitada");
app.Logger.LogInformation("🚀 Aplicación iniciada correctamente en {Environment}", app.Environment.EnvironmentName);

app.Run();
