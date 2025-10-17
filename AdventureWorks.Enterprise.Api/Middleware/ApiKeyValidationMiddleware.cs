using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Net;

namespace AdventureWorks.Enterprise.Api.Middleware
{
    /// <summary>
    /// Middleware para validar API Key en todas las peticiones
    /// </summary>
    public class ApiKeyValidationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IConfiguration _configuration;
        private readonly ILogger<ApiKeyValidationMiddleware> _logger;
        private readonly string _apiKeyHeaderName = "X-API-Key";

        public ApiKeyValidationMiddleware(
            RequestDelegate next, 
            IConfiguration configuration,
            ILogger<ApiKeyValidationMiddleware> logger)
        {
            _next = next;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Obtener la API Key configurada
            var expectedApiKey = _configuration["ApiKeySettings:ApiKey"];
            
            // Validar que la API Key esté configurada
            if (string.IsNullOrEmpty(expectedApiKey))
            {
                _logger.LogError("API Key no configurada en el servidor");
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                await context.Response.WriteAsync("Error de configuración del servidor");
                return;
            }

            // Obtener la API Key del header de la petición
            if (!context.Request.Headers.TryGetValue(_apiKeyHeaderName, out var extractedApiKey))
            {
                _logger.LogWarning("Petición sin API Key desde {RemoteIpAddress} a {Path}", 
                    context.Connection.RemoteIpAddress, context.Request.Path);
                
                context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                await context.Response.WriteAsync("API Key requerida. Incluya el header X-API-Key.");
                return;
            }

            // Validar la API Key
            if (!expectedApiKey.Equals(extractedApiKey))
            {
                _logger.LogWarning("API Key inválida desde {RemoteIpAddress} a {Path}. Key proporcionada: {ApiKeyMask}", 
                    context.Connection.RemoteIpAddress, 
                    context.Request.Path,
                    MaskApiKey(extractedApiKey));
                
                context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                await context.Response.WriteAsync("API Key inválida.");
                return;
            }

            // API Key válida, continuar con el siguiente middleware
            _logger.LogDebug("API Key válida para petición a {Path}", context.Request.Path);
            await _next(context);
        }

        /// <summary>
        /// Enmascara la API Key para logging seguro
        /// </summary>
        /// <param name="apiKey">API Key a enmascarar</param>
        /// <returns>API Key enmascarada</returns>
        private static string MaskApiKey(string? apiKey)
        {
            if (string.IsNullOrEmpty(apiKey))
                return "NULL";
            
            if (apiKey.Length <= 4)
                return "****";
            
            return $"{apiKey[..2]}****{apiKey[^2..]}";
        }
    }

    /// <summary>
    /// Extensiones para registrar el middleware de API Key
    /// </summary>
    public static class ApiKeyValidationMiddlewareExtensions
    {
        /// <summary>
        /// Registra el middleware de validación de API Key
        /// </summary>
        /// <param name="builder">Application builder</param>
        /// <returns>Application builder</returns>
        public static IApplicationBuilder UseApiKeyValidation(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<ApiKeyValidationMiddleware>();
        }
    }
}