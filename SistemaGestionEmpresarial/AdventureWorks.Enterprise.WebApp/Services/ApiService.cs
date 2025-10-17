using AdventureWorks.Enterprise.WebApp.Models;
using System.Text.Json;
using System.Text;
using Microsoft.Extensions.Options;

namespace AdventureWorks.Enterprise.WebApp.Services
{
    /// <summary>
    /// Servicio para realizar operaciones CRUD contra la API de AdventureWorks Enterprise.
    /// Proporciona métodos para gestionar empleados, productos, órdenes de venta e inventario.
    /// </summary>
    /// <remarks>
    /// Este servicio encapsula todas las operaciones HTTP hacia la API externa y maneja
    /// la serialización/deserialización JSON, logging y manejo de errores de manera consistente.
    /// </remarks>
    public class ApiService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<ApiService> _logger;

        /// <summary>
        /// Inicializa una nueva instancia del servicio ApiService.
        /// </summary>
        /// <param name="httpClient">Cliente HTTP configurado para comunicarse con la API</param>
        /// <param name="logger">Logger para registrar operaciones y errores</param>
        public ApiService(HttpClient httpClient, ILogger<ApiService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;

            // Log de configuración de headers (solo en desarrollo)
            LogHttpClientConfiguration();
        }

        /// <summary>
        /// Registra la configuración actual del HttpClient para propósitos de depuración.
        /// </summary>
        /// <remarks>
        /// Este método verifica y registra la URL base, timeout, headers configurados
        /// y especialmente la presencia y configuración de la X-API-Key.
        /// </remarks>
        private void LogHttpClientConfiguration()
        {
            try
            {
                _logger.LogInformation("🔧 Configuración de HttpClient:");
                _logger.LogInformation("🔧 Base URL: {BaseUrl}", _httpClient.BaseAddress?.ToString() ?? "No configurada");
                _logger.LogInformation("🔧 Timeout: {Timeout}", _httpClient.Timeout);
                
                // Verificar si el header X-API-Key está configurado
                if (_httpClient.DefaultRequestHeaders.Contains("X-API-Key"))
                {
                    var apiKeyValues = _httpClient.DefaultRequestHeaders.GetValues("X-API-Key");
                    var apiKey = apiKeyValues.FirstOrDefault() ?? "No encontrada";
                    _logger.LogInformation("🔧 X-API-Key configurada: {ApiKeyMask}", 
                        apiKey.Length > 4 ? $"{apiKey[..2]}****{apiKey[^2..]}" : "****");
                }
                else
                {
                    _logger.LogWarning("🔧 X-API-Key NO configurada en DefaultRequestHeaders");
                }

                // Log de otros headers configurados
                var headerCount = _httpClient.DefaultRequestHeaders.Count();
                _logger.LogInformation("🔧 Total headers configurados: {HeaderCount}", headerCount);
                
                foreach (var header in _httpClient.DefaultRequestHeaders)
                {
                    _logger.LogDebug("Header: {HeaderName} = {HeaderValue}", 
                        header.Key, 
                        header.Key == "X-API-Key" ? "****" : string.Join(", ", header.Value));
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al verificar configuración de HttpClient");
            }
        }

        #region Employee CRUD Operations

        /// <summary>
        /// Obtiene la lista completa de empleados desde la API.
        /// </summary>
        /// <returns>
        /// Una lista de objetos <see cref="EmployeeDto"/> que contiene todos los empleados.
        /// Retorna una lista vacía si ocurre un error o no hay empleados.
        /// </returns>
        /// <remarks>
        /// Este método realiza una petición GET a /api/employees y maneja automáticamente
        /// errores de conexión, timeouts y problemas de autorización.
        /// </remarks>
        /// <example>
        /// <code>
        /// var empleados = await apiService.GetEmployeesAsync();
        /// foreach (var empleado in empleados)
        /// {
        ///     Console.WriteLine($"{empleado.FullName} - {empleado.DepartmentName}");
        /// }
        /// </code>
        /// </example>
        public async Task<List<EmployeeDto>> GetEmployeesAsync()
        {
            try
            {
                _logger.LogInformation("Obteniendo lista de empleados desde: {BaseUrl}api/employees", _httpClient.BaseAddress);
                
                var response = await _httpClient.GetAsync("api/employees");
                
                _logger.LogInformation("Respuesta recibida: {StatusCode}", response.StatusCode);
                
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    _logger.LogDebug("JSON recibido: {Json}", json);
                    
                    return JsonSerializer.Deserialize<List<EmployeeDto>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<EmployeeDto>();
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Error en la respuesta del API: {StatusCode} - {Content}", response.StatusCode, errorContent);
                    
                    // Si es un error 401 (Unauthorized), probablemente es un problema de API Key
                    if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                    {
                        _logger.LogError("🔐 Error de autorización - Verificar configuración de X-API-Key");
                    }
                    
                    return new List<EmployeeDto>();
                }
            }
            catch (HttpRequestException httpEx)
            {
                _logger.LogError(httpEx, "Error de conexión HTTP al obtener empleados. URL: {BaseUrl}", _httpClient.BaseAddress);
                return new List<EmployeeDto>();
            }
            catch (TaskCanceledException tcEx)
            {
                _logger.LogError(tcEx, "Timeout al obtener empleados. URL: {BaseUrl}", _httpClient.BaseAddress);
                return new List<EmployeeDto>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error inesperado al obtener empleados");
                return new List<EmployeeDto>();
            }
        }

        /// <summary>
        /// Obtiene un empleado específico por su ID.
        /// </summary>
        /// <param name="id">ID único del empleado a obtener</param>
        /// <returns>
        /// Un objeto <see cref="EmployeeDto"/> si el empleado existe, 
        /// o null si no se encuentra o ocurre un error.
        /// </returns>
        /// <example>
        /// <code>
        /// var empleado = await apiService.GetEmployeeAsync(123);
        /// if (empleado != null)
        /// {
        ///     Console.WriteLine($"Empleado encontrado: {empleado.FullName}");
        /// }
        /// </code>
        /// </example>
        public async Task<EmployeeDto?> GetEmployeeAsync(int id)
        {
            try
            {
                _logger.LogInformation("Obteniendo empleado con ID: {EmployeeId}", id);
                
                var response = await _httpClient.GetAsync($"api/employees/{id}");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<EmployeeDto>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                }
                else
                {
                    _logger.LogWarning("Empleado con ID {EmployeeId} no encontrado: {StatusCode}", id, response.StatusCode);
                    
                    // Log adicional para errores de autorización
                    if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                    {
                        _logger.LogError("🔐 Error de autorización al obtener empleado - Verificar X-API-Key");
                    }
                    
                    return null;
                }
            }
             catch (HttpRequestException httpEx)
            {
                _logger.LogError(httpEx, "Error de conexión HTTP al obtener empleado {EmployeeId}", id);
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener empleado {EmployeeId}", id);
                return null;
            }
        }

        /// <summary>
        /// Crea un nuevo empleado en el sistema.
        /// </summary>
        /// <param name="employee">Datos del empleado a crear</param>
        /// <returns>
        /// true si el empleado se creó exitosamente, false en caso contrario.
        /// </returns>
        /// <exception cref="ArgumentException">
        /// Se lanza cuando los datos del empleado son inválidos.
        /// </exception>
        /// <exception cref="InvalidOperationException">
        /// Se lanza cuando hay un conflicto (ej: empleado ya existe).
        /// </exception>
        /// <exception cref="UnauthorizedAccessException">
        /// Se lanza cuando no se tiene autorización para crear empleados.
        /// </exception>
        /// <exception cref="HttpRequestException">
        /// Se lanza cuando hay problemas de conexión con el servidor.
        /// </exception>
        /// <exception cref="TaskCanceledException">
        /// Se lanza cuando la operación excede el tiempo límite.
        /// </exception>
        /// <example>
        /// <code>
        /// var nuevoEmpleado = new EmployeeDto 
        /// { 
        ///     FullName = "Juan Pérez",
        ///     DepartmentName = "IT"
        /// };
        /// 
        /// try
        /// {
        ///     var creado = await apiService.CreateEmployeeAsync(nuevoEmpleado);
        ///     if (creado)
        ///     {
        ///         Console.WriteLine("Empleado creado exitosamente");
        ///     }
        /// }
        /// catch (ArgumentException ex)
        /// {
        ///     Console.WriteLine($"Datos inválidos: {ex.Message}");
        /// }
        /// </code>
        /// </example>
        public async Task<bool> CreateEmployeeAsync(EmployeeDto employee)
        {
            try
            {
                _logger.LogInformation("Creando nuevo empleado: {EmployeeName}", employee.FullName);
                
                var json = JsonSerializer.Serialize(employee, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                
                _logger.LogDebug("JSON enviado: {Json}", json);
                
                var response = await _httpClient.PostAsync("api/employees", content);
                
                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation("Empleado creado exitosamente: {EmployeeName}", employee.FullName);
                    return true;
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Error al crear empleado: {StatusCode} - {Content}", response.StatusCode, errorContent);
                    
                    // Manejo específico de errores de autorización
                    if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                    {
                        _logger.LogError("🔐 Error de autorización al crear empleado - Verificar X-API-Key");
                        throw new UnauthorizedAccessException("No autorizado para crear empleados. Verifique la configuración de API Key.");
                    }
                    
                    // Lanzar excepción específica según el código de estado
                    if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                    {
                        throw new ArgumentException($"Datos inválidos: {errorContent}");
                    }
                    else if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
                    {
                        throw new InvalidOperationException($"Conflicto: {errorContent}");
                    }
                    else
                    {
                        throw new HttpRequestException($"Error del servidor: {response.StatusCode} - {errorContent}");
                    }
                }
            }
            catch (ArgumentException)
            {
                // Re-lanzar excepciones específicas
                throw;
            }
            catch (InvalidOperationException)
            {
                // Re-lanzar excepciones específicas
                throw;
            }
            catch (UnauthorizedAccessException)
            {
                // Re-lanzar excepciones de autorización
                throw;
            }
            catch (HttpRequestException httpEx)
            {
                _logger.LogError(httpEx, "Error de conexión HTTP al crear empleado: {EmployeeName}", employee.FullName);
                throw new HttpRequestException("Error de conexión con el servidor.", httpEx);
            }
            catch (TaskCanceledException tcEx)
            {
                _logger.LogError(tcEx, "Timeout al crear empleado: {EmployeeName}", employee.FullName);
                throw new TaskCanceledException("La operación tardó demasiado tiempo.", tcEx);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error inesperado al crear empleado: {EmployeeName}", employee.FullName);
                throw new Exception("Error inesperado al crear el empleado.", ex);
            }
        }

        /// <summary>
        /// Actualiza los datos de un empleado existente.
        /// </summary>
        /// <param name="id">ID del empleado a actualizar</param>
        /// <param name="employee">Nuevos datos del empleado</param>
        /// <returns>
        /// true si el empleado se actualizó exitosamente, false en caso contrario.
        /// </returns>
        /// <exception cref="ArgumentException">
        /// Se lanza cuando los datos del empleado son inválidos.
        /// </exception>
        /// <exception cref="InvalidOperationException">
        /// Se lanza cuando el empleado no existe o hay un conflicto.
        /// </exception>
        /// <exception cref="UnauthorizedAccessException">
        /// Se lanza cuando no se tiene autorización para actualizar empleados.
        /// </exception>
        /// <exception cref="HttpRequestException">
        /// Se lanza cuando hay problemas de conexión con el servidor.
        /// </exception>
        /// <exception cref="TaskCanceledException">
        /// Se lanza cuando la operación excede el tiempo límite.
        /// </exception>
        public async Task<bool> UpdateEmployeeAsync(int id, EmployeeDto employee)
        {
            try
            {
                _logger.LogInformation("Actualizando empleado {EmployeeId}: {EmployeeName}", id, employee.FullName);
                
                var json = JsonSerializer.Serialize(employee, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PutAsync($"api/employees/{id}", content);
                
                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation("Empleado actualizado exitosamente: {EmployeeId}", id);
                    return true;
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Error al actualizar empleado {EmployeeId}: {StatusCode} - {Content}", id, response.StatusCode, errorContent);
                    
                    // Manejo específico de errores de autorización
                    if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                    {
                        _logger.LogError("🔐 Error de autorización al actualizar empleado - Verificar X-API-Key");
                        throw new UnauthorizedAccessException("No autorizado para actualizar empleados. Verifique la configuración de API Key.");
                    }
                    
                    // Lanzar excepción específica según el código de estado
                    if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                    {
                        throw new InvalidOperationException("Empleado no encontrado.");
                    }
                    else if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                    {
                        throw new ArgumentException($"Datos inválidos: {errorContent}");
                    }
                    else if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
                    {
                        throw new InvalidOperationException($"Conflicto: {errorContent}");
                    }
                    else
                    {
                        throw new HttpRequestException($"Error del servidor: {response.StatusCode} - {errorContent}");
                    }
                }
            }
            catch (ArgumentException)
            {
                // Re-lanzar excepciones específicas
                throw;
            }
            catch (InvalidOperationException)
            {
                // Re-lanzar excepciones específicas
                throw;
            }
            catch (UnauthorizedAccessException)
            {
                // Re-lanzar excepciones de autorización
                throw;
            }
            catch (HttpRequestException httpEx)
            {
                _logger.LogError(httpEx, "Error de conexión HTTP al actualizar empleado {EmployeeId}", id);
                throw new HttpRequestException("Error de conexión con el servidor.", httpEx);
            }
            catch (TaskCanceledException tcEx)
            {
                _logger.LogError(tcEx, "Timeout al actualizar empleado {EmployeeId}", id);
                throw new TaskCanceledException("La operación tardó demasiado tiempo.", tcEx);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error inesperado al actualizar empleado {EmployeeId}", id);
                throw new Exception("Error inesperado al actualizar el empleado.", ex);
            }
        }

        /// <summary>
        /// Elimina un empleado del sistema.
        /// </summary>
        /// <param name="id">ID del empleado a eliminar</param>
        /// <returns>
        /// true si el empleado se eliminó exitosamente, false en caso contrario.
        /// </returns>
        /// <remarks>
        /// Este método no lanza excepciones, pero registra todos los errores en el log.
        /// Retorna false si ocurre cualquier error durante la eliminación.
        /// </remarks>
        public async Task<bool> DeleteEmployeeAsync(int id)
        {
            try
            {
                _logger.LogInformation("Eliminando empleado: {EmployeeId}", id);
                
                var response = await _httpClient.DeleteAsync($"api/employees/{id}");
                
                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation("Empleado eliminado exitosamente: {EmployeeId}", id);
                    return true;
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Error al eliminar empleado {EmployeeId}: {StatusCode} - {Content}", id, response.StatusCode, errorContent);
                    
                    // Log específico para errores de autorización
                    if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                    {
                        _logger.LogError("🔐 Error de autorización al eliminar empleado - Verificar X-API-Key");
                    }
                    
                    return false;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar empleado {EmployeeId}", id);
                return false;
            }
        }

        #endregion

        #region Product Operations

        /// <summary>
        /// Obtiene la lista completa de productos desde la API.
        /// </summary>
        /// <returns>
        /// Una lista de objetos <see cref="ProductDto"/> que contiene todos los productos.
        /// Retorna una lista vacía si ocurre un error o no hay productos.
        /// </returns>
        public async Task<List<ProductDto>> GetProductsAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("api/products");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<List<ProductDto>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<ProductDto>();
                }
                
                // Log específico para errores de autorización
                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    _logger.LogError("🔐 Error de autorización al obtener productos - Verificar X-API-Key");
                }
                
                return new List<ProductDto>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener productos");
                return new List<ProductDto>();
            }
        }

        #endregion

        #region Orders Operations

        /// <summary>
        /// Obtiene la lista completa de órdenes de venta desde la API.
        /// </summary>
        /// <returns>
        /// Una lista de objetos <see cref="SalesOrderHeaderDto"/> que contiene todas las órdenes.
        /// Retorna una lista vacía si ocurre un error o no hay órdenes.
        /// </returns>
        public async Task<List<SalesOrderHeaderDto>> GetOrdersAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("api/orders");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<List<SalesOrderHeaderDto>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<SalesOrderHeaderDto>();
                }
                
                // Log específico para errores de autorización
                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    _logger.LogError("🔐 Error de autorización al obtener órdenes - Verificar X-API-Key");
                }
                
                return new List<SalesOrderHeaderDto>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener órdenes");
                return new List<SalesOrderHeaderDto>();
            }
        }

        #endregion

        #region Department Operations

        /// <summary>
        /// Obtiene la lista de todos los departamentos disponibles.
        /// </summary>
        /// <returns>
        /// Una lista de objetos <see cref="DepartmentDto"/> que contiene todos los departamentos.
        /// Retorna una lista vacía si ocurre un error o no hay departamentos.
        /// </returns>
        public async Task<List<DepartmentDto>> GetDepartmentsAsync()
        {
            try
            {
                _logger.LogInformation("Obteniendo lista de departamentos");
                
                var response = await _httpClient.GetAsync("api/employees/departments");
                
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var departments = JsonSerializer.Deserialize<List<DepartmentDto>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<DepartmentDto>();
                    
                    _logger.LogInformation("Se obtuvieron {Count} departamentos", departments.Count);
                    return departments;
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Error al obtener departamentos: {StatusCode} - {Content}", response.StatusCode, errorContent);
                    
                    // Log específico para errores de autorización
                    if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                    {
                        _logger.LogError("🔐 Error de autorización al obtener departamentos - Verificar X-API-Key");
                    }
                    
                    return new List<DepartmentDto>();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener departamentos");
                return new List<DepartmentDto>();
            }
        }

        #endregion

        #region Sales Portal Operations

        /// <summary>
        /// Obtiene todas las órdenes de venta para el portal de ventas.
        /// </summary>
        /// <returns>
        /// Una lista de objetos <see cref="SalesOrderHeaderDto"/> con información completa de órdenes.
        /// Retorna una lista vacía si ocurre un error.
        /// </returns>
        /// <remarks>
        /// Este método está optimizado para el portal de ventas e incluye información
        /// adicional del cliente y vendedor.
        /// </remarks>
        public async Task<List<SalesOrderHeaderDto>> GetSalesOrdersAsync()
        {
            try
            {
                _logger.LogInformation("Obteniendo órdenes de ventas");
                
                var response = await _httpClient.GetAsync("api/orders");
                
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var orders = JsonSerializer.Deserialize<List<SalesOrderHeaderDto>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<SalesOrderHeaderDto>();
                    
                    _logger.LogInformation("Se obtuvieron {Count} órdenes de ventas", orders.Count);
                    return orders;
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Error al obtener órdenes de ventas: {StatusCode} - {Content}", response.StatusCode, errorContent);
                    
                    // Log específico para errores de autorización
                    if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                    {
                        _logger.LogError("🔐 Error de autorización al obtener órdenes de ventas - Verificar X-API-Key");
                    }
                    
                    return new List<SalesOrderHeaderDto>();
                }
            }
            catch (HttpRequestException httpEx)
            {
                _logger.LogError(httpEx, "Error de conexión HTTP al obtener órdenes de ventas");
                return new List<SalesOrderHeaderDto>();
            }
            catch (TaskCanceledException tcEx)
            {
                _logger.LogError(tcEx, "Timeout al obtener órdenes de ventas");
                return new List<SalesOrderHeaderDto>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error inesperado al obtener órdenes de ventas");
                return new List<SalesOrderHeaderDto>();
            }
        }

        /// <summary>
        /// Obtiene órdenes de venta con paginación, búsqueda y ordenamiento.
        /// </summary>
        /// <param name="page">Número de página (empezando en 1)</param>
        /// <param name="pageSize">Cantidad de registros por página (máximo recomendado: 100)</param>
        /// <param name="searchTerm">Término de búsqueda opcional para filtrar órdenes</param>
        /// <param name="sortBy">Campo por el cual ordenar (ej: "OrderDate", "CustomerName")</param>
        /// <param name="sortDescending">true para orden descendente, false para ascendente</param>
        /// <returns>
        /// Un objeto <see cref="PaginatedOrdersResult"/> que contiene las órdenes paginadas
        /// e información de paginación.
        /// </returns>
        /// <example>
        /// <code>
        /// // Obtener la primera página con 20 órdenes, ordenadas por fecha descendente
        /// var resultado = await apiService.GetSalesOrdersPaginatedAsync(
        ///     page: 1, 
        ///     pageSize: 20, 
        ///     searchTerm: "Adventure", 
        ///     sortBy: "OrderDate", 
        ///     sortDescending: true
        /// );
        /// 
        /// Console.WriteLine($"Página {resultado.Pagination.CurrentPage} de {resultado.Pagination.TotalPages}");
        /// foreach (var orden in resultado.Data)
        /// {
        ///     Console.WriteLine($"Orden: {orden.SalesOrderId} - Cliente: {orden.CustomerName}");
        /// }
        /// </code>
        /// </example>
        public async Task<PaginatedOrdersResult> GetSalesOrdersPaginatedAsync(
            int page = 1, 
            int pageSize = 20, 
            string? searchTerm = null,
            string sortBy = "OrderDate",
            bool sortDescending = true)
        {
            try
            {
                _logger.LogInformation("Obteniendo órdenes paginadas - Página: {Page}, Tamaño: {PageSize}", page, pageSize);
                
                var queryParams = new List<string>
                {
                    $"page={page}",
                    $"pageSize={pageSize}",
                    $"sortBy={sortBy}",
                    $"sortDescending={sortDescending.ToString().ToLower()}"
                };

                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    queryParams.Add($"search={Uri.EscapeDataString(searchTerm)}");
                }

                var queryString = string.Join("&", queryParams);
                var response = await _httpClient.GetAsync($"api/orders/paginated?{queryString}");
                
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var result = JsonSerializer.Deserialize<PaginatedOrdersResult>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    
                    _logger.LogInformation("Se obtuvieron {Count} órdenes paginadas de {Total} totales (Página {Page}/{TotalPages})", 
                        result?.Data?.Count ?? 0, result?.Pagination?.TotalRecords ?? 0, page, result?.Pagination?.TotalPages ?? 0);
                    
                    return result ?? new PaginatedOrdersResult();
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Error al obtener órdenes paginadas: {StatusCode} - {Content}", response.StatusCode, errorContent);
                    
                    // Log específico para errores de autorización
                    if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                    {
                        _logger.LogError("🔐 Error de autorización al obtener órdenes paginadas - Verificar X-API-Key");
                    }
                    
                    return new PaginatedOrdersResult();
                }
            }
            catch (HttpRequestException httpEx)
            {
                _logger.LogError(httpEx, "Error de conexión HTTP al obtener órdenes paginadas");
                return new PaginatedOrdersResult();
            }
            catch (TaskCanceledException tcEx)
            {
                _logger.LogError(tcEx, "Timeout al obtener órdenes paginadas");
                return new PaginatedOrdersResult();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error inesperado al obtener órdenes paginadas");
                return new PaginatedOrdersResult();
            }
        }

        /// <summary>
        /// Obtiene una orden de venta específica por su ID.
        /// </summary>
        /// <param name="orderId">ID único de la orden de venta</param>
        /// <returns>
        /// Un objeto <see cref="SalesOrderHeaderDto"/> si la orden existe,
        /// o null si no se encuentra o ocurre un error.
        /// </returns>
        public async Task<SalesOrderHeaderDto?> GetSalesOrderAsync(int orderId)
        {
            try
            {
                _logger.LogInformation("Obteniendo orden de venta con ID: {OrderId}", orderId);
                
                var response = await _httpClient.GetAsync($"api/orders/{orderId}");
                
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var order = JsonSerializer.Deserialize<SalesOrderHeaderDto>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    
                    _logger.LogInformation("Orden de venta {OrderId} obtenida exitosamente", orderId);
                    return order;
                }
                else
                {
                    _logger.LogWarning("Orden de venta con ID {OrderId} no encontrada: {StatusCode}", orderId, response.StatusCode);
                    
                    // Log específico para errores de autorización
                    if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                    {
                        _logger.LogError("🔐 Error de autorización al obtener orden de venta - Verificar X-API-Key");
                    }
                    
                    return null;
                }
            }
            catch (HttpRequestException httpEx)
            {
                _logger.LogError(httpEx, "Error de conexión HTTP al obtener orden de venta {OrderId}", orderId);
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener orden de venta {OrderId}", orderId);
                return null;
            }
        }

        /// <summary>
        /// Obtiene los detalles de línea de una orden de venta específica.
        /// </summary>
        /// <param name="orderId">ID de la orden de venta</param>
        /// <returns>
        /// Una lista de objetos <see cref="SalesOrderDetailDto"/> que contiene todos los
        /// detalles de la orden. Retorna una lista vacía si ocurre un error.
        /// </returns>
        /// <remarks>
        /// Los detalles incluyen información del producto, cantidad, precios y totales
        /// para cada línea de la orden de venta.
        /// </remarks>
        public async Task<List<SalesOrderDetailDto>> GetSalesOrderDetailsAsync(int orderId)
        {
            try
            {
                _logger.LogInformation("Obteniendo detalles de orden de venta ID: {OrderId}", orderId);
                
                var response = await _httpClient.GetAsync($"api/orders/{orderId}/details");
                
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var details = JsonSerializer.Deserialize<List<SalesOrderDetailDto>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<SalesOrderDetailDto>();
                    
                    _logger.LogInformation("Se obtuvieron {Count} detalles para la orden {OrderId}", details.Count, orderId);
                    return details;
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Error al obtener detalles de orden {OrderId}: {StatusCode} - {Content}", orderId, response.StatusCode, errorContent);
                    
                    // Log específico para errores de autorización
                    if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                    {
                        _logger.LogError("🔐 Error de autorización al obtener detalles de orden - Verificar X-API-Key");
                    }
                    
                    return new List<SalesOrderDetailDto>();
                }
            }
            catch (HttpRequestException httpEx)
            {
                _logger.LogError(httpEx, "Error de conexión HTTP al obtener detalles de orden {OrderId}", orderId);
                return new List<SalesOrderDetailDto>();
            }
            catch (TaskCanceledException tcEx)
            {
                _logger.LogError(tcEx, "Timeout al obtener detalles de orden {OrderId}", orderId);
                return new List<SalesOrderDetailDto>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error inesperado al obtener detalles de orden {OrderId}", orderId);
                return new List<SalesOrderDetailDto>();
            }
        }

        #endregion

        #region Inventory Operations for Production Portal

        /// <summary>
        /// Obtiene el inventario detallado de productos para el portal de producción.
        /// </summary>
        /// <returns>
        /// Una lista de objetos <see cref="ProductInventoryDetailedDto"/> que contiene
        /// información detallada del inventario incluyendo ubicaciones, valores y estadísticas.
        /// Retorna una lista vacía si ocurre un error.
        /// </returns>
        /// <remarks>
        /// Este método está optimizado para el portal de producción e incluye información
        /// detallada sobre ubicaciones, valores monetarios y niveles de stock.
        /// </remarks>
        public async Task<List<ProductInventoryDetailedDto>> GetDetailedInventoryAsync()
        {
            try
            {
                _logger.LogInformation("Obteniendo inventario detallado");
                
                var response = await _httpClient.GetAsync("api/products/inventory/detailed");
                
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var inventory = JsonSerializer.Deserialize<List<ProductInventoryDetailedDto>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<ProductInventoryDetailedDto>();
                    
                    _logger.LogInformation("Se obtuvieron {Count} registros de inventario detallado", inventory.Count);
                    return inventory;
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Error al obtener inventario detallado: {StatusCode} - {Content}", response.StatusCode, errorContent);
                    
                    // Log específico para errores de autorización
                    if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                    {
                        _logger.LogError("🔐 Error de autorización al obtener inventario - Verificar X-API-Key");
                    }
                    
                    return new List<ProductInventoryDetailedDto>();
                }
            }
            catch (HttpRequestException httpEx)
            {
                _logger.LogError(httpEx, "Error de conexión HTTP al obtener inventario detallado");
                return new List<ProductInventoryDetailedDto>();
            }
            catch (TaskCanceledException tcEx)
            {
                _logger.LogError(tcEx, "Timeout al obtener inventario detallado");
                return new List<ProductInventoryDetailedDto>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error inesperado al obtener inventario detallado");
                return new List<ProductInventoryDetailedDto>();
            }
        }

        /// <summary>
        /// Obtiene estadísticas generales del inventario.
        /// </summary>
        /// <returns>
        /// Un objeto <see cref="InventoryStatisticsDto"/> con estadísticas agregadas del inventario,
        /// o null si ocurre un error.
        /// </returns>
        /// <remarks>
        /// Las estadísticas incluyen totales de productos, valores monetarios,
        /// productos con stock bajo y ubicaciones disponibles.
        /// </remarks>
        public async Task<InventoryStatisticsDto?> GetInventoryStatisticsAsync()
        {
            try
            {
                _logger.LogInformation("Obteniendo estadísticas de inventario");
                
                var response = await _httpClient.GetAsync("api/products/inventory/statistics");
                
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var statistics = JsonSerializer.Deserialize<InventoryStatisticsDto>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    
                    _logger.LogInformation("Estadísticas de inventario obtenidas exitosamente");
                    return statistics;
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Error al obtener estadísticas de inventario: {StatusCode} - {Content}", response.StatusCode, errorContent);
                    
                    // Log específico para errores de autorización
                    if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                    {
                        _logger.LogError("🔐 Error de autorización al obtener estadísticas - Verificar X-API-Key");
                    }
                    
                    return null;
                }
            }
            catch (HttpRequestException httpEx)
            {
                _logger.LogError(httpEx, "Error de conexión HTTP al obtener estadísticas de inventario");
                return null;
            }
            catch (TaskCanceledException tcEx)
            {
                _logger.LogError(tcEx, "Timeout al obtener estadísticas de inventario");
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error inesperado al obtener estadísticas de inventario");
                return null;
            }
        }

        /// <summary>
        /// Obtiene análisis de inventario agrupado por ubicación.
        /// </summary>
        /// <returns>
        /// Una lista de objetos <see cref="LocationAnalysisDto"/> que contiene
        /// análisis detallado por ubicación de almacén.
        /// Retorna una lista vacía si ocurre un error.
        /// </returns>
        /// <remarks>
        /// Este análisis proporciona información sobre la distribución del inventario
        /// por ubicaciones, incluyendo conteos de productos y valores totales por ubicación.
        /// </remarks>
        public async Task<List<LocationAnalysisDto>> GetLocationAnalysisAsync()
        {
            try
            {
                _logger.LogInformation("Obteniendo análisis por ubicación");
                
                var response = await _httpClient.GetAsync("api/products/inventory/locations-analysis");
                
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var analysis = JsonSerializer.Deserialize<List<LocationAnalysisDto>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<LocationAnalysisDto>();
                    
                    _logger.LogInformation("Se obtuvieron {Count} ubicaciones para análisis", analysis.Count);
                    return analysis;
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Error al obtener análisis por ubicación: {StatusCode} - {Content}", response.StatusCode, errorContent);
                    
                    // Log específico para errores de autorización
                    if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                    {
                        _logger.LogError("🔐 Error de autorización al obtener análisis - Verificar X-API-Key");
                    }
                    
                    return new List<LocationAnalysisDto>();
                }
            }
            catch (HttpRequestException httpEx)
            {
                _logger.LogError(httpEx, "Error de conexión HTTP al obtener análisis por ubicación");
                return new List<LocationAnalysisDto>();
            }
            catch (TaskCanceledException tcEx)
            {
                _logger.LogError(tcEx, "Timeout al obtener análisis por ubicación");
                return new List<LocationAnalysisDto>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error inesperado al obtener análisis por ubicación");
                return new List<LocationAnalysisDto>();
            }
        }

        #endregion
    }
}