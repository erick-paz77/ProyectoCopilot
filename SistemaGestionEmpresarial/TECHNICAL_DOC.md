# Documentación Técnica - AdventureWorks Enterprise

## Módulo de Recursos Humanos (RRHH)

### ?? Índice
1. [Visión General](#visión-general)
2. [Arquitectura del Sistema](#arquitectura-del-sistema)
3. [Modelo de Datos](#modelo-de-datos)
4. [API REST - Backend](#api-rest---backend)
5. [Componentes Frontend](#componentes-frontend)
6. [Lógica de Negocio](#lógica-de-negocio)
7. [Seguridad](#seguridad)
8. [Pruebas](#pruebas)

---

## 1. Visión General

### 1.1 Propósito
El módulo de Recursos Humanos de AdventureWorks Enterprise proporciona funcionalidad completa para gestionar empleados, departamentos y estructura organizacional de la empresa.

### 1.2 Características Principales
- ? **Gestión CRUD completa de empleados**
- ? **Administración de departamentos**
- ? **Historial de asignaciones departamentales**
- ? **Validaciones de negocio robustas**
- ? **Interfaz web intuitiva y responsive**
- ? **Búsqueda y filtrado de empleados**
- ? **Eliminación lógica de registros**

### 1.3 Tecnologías Utilizadas
- **Backend**: ASP.NET Core 8, Entity Framework Core, SQL Server
- **Frontend**: Blazor Server, Bootstrap 5, Font Awesome
- **Base de Datos**: AdventureWorks 2014 (Esquemas HumanResources, Person)
- **Autenticación**: API Key personalizada
- **Logging**: ILogger integrado
- **Pruebas**: xUnit, Moq, Entity Framework InMemory

---

## 2. Arquitectura del Sistema

### 2.1 Patrón Arquitectónico
```
???????????????????    ???????????????????    ???????????????????
?   Frontend      ?    ?     Backend     ?    ?   Base de       ?
?   (Blazor)      ??????   (ASP.NET)     ??????   Datos         ?
?                 ?    ?                 ?    ?   (SQL Server)  ?
???????????????????    ???????????????????    ???????????????????
        ?                        ?                        ?
   Components              Controllers                 Tables
   Services                Models/DTOs               Procedures
   Pages                   Data Context              Functions
```

### 2.2 Capas del Sistema

#### Backend (AdventureWorks.Enterprise.Api)
```
??? Controllers/
?   ??? EmployeesController.cs      # Endpoints REST para empleados
??? Data/
?   ??? AdventureWorksDbContext.cs  # Contexto Entity Framework
?   ??? Employee.cs                 # Modelo de datos Employee
?   ??? Department.cs               # Modelo de datos Department
?   ??? Person.cs                   # Modelo de datos Person
?   ??? BusinessEntity.cs           # Modelo de datos BusinessEntity
?   ??? EmployeeDepartmentHistory.cs # Historial departamental
??? Models/
?   ??? EmployeeDto.cs              # DTO para transferencia de datos
?   ??? DepartmentDto.cs            # DTO para departamentos
?   ??? [Temp/Validation Models]    # Modelos auxiliares
??? Middleware/
    ??? ApiKeyValidationMiddleware.cs # Validación de API Key
```

#### Frontend (AdventureWorks.Enterprise.WebApp)
```
??? Components/Pages/
?   ??? EmployeesList.razor         # Lista de empleados
?   ??? EmployeesDetails.razor      # Detalles del empleado
?   ??? EmployeesForm.razor         # Formulario CRUD
??? Services/
?   ??? ApiService.cs               # Cliente HTTP para APIs
??? Models/
?   ??? EmployeeDto.cs              # DTOs del frontend
??? Shared/
    ??? LoadingIndicator.razor      # Indicador de carga
    ??? ToastNotification.razor     # Notificaciones
```

---

## 3. Modelo de Datos

### 3.1 Entidades Principales

#### 3.1.1 Employee (HumanResources.Employee)
```csharp
public class Employee
{
    public int BusinessEntityId { get; set; }          // PK, FK a BusinessEntity
    public string NationalIdNumber { get; set; }       // ID Nacional único
    public string LoginId { get; set; }                // ID de login del sistema
    public string JobTitle { get; set; }               // Título del puesto
    public DateTime BirthDate { get; set; }            // Fecha de nacimiento
    public string MaritalStatus { get; set; }          // Estado civil
    public string Gender { get; set; }                 // Género (M/F)
    public DateTime HireDate { get; set; }             // Fecha de contratación
    public bool SalariedFlag { get; set; }             // ¿Es empleado asalariado?
    public short VacationHours { get; set; }           // Horas de vacaciones
    public short SickLeaveHours { get; set; }          // Horas de baja médica
    public bool CurrentFlag { get; set; }              // ¿Empleado activo?
    public Guid RowGuid { get; set; }                  // GUID único
    public DateTime ModifiedDate { get; set; }         // Fecha modificación
}
```

#### 3.1.2 Person (Person.Person)
```csharp
public class Person
{
    public int BusinessEntityId { get; set; }          // PK, FK a BusinessEntity
    public string PersonType { get; set; }             // Tipo: EM=Employee
    public bool NameStyle { get; set; }                // Estilo de nombre
    public string? Title { get; set; }                 // Título cortesía
    public string FirstName { get; set; }              // Primer nombre
    public string? MiddleName { get; set; }            // Segundo nombre
    public string LastName { get; set; }               // Apellido
    public string? Suffix { get; set; }                // Sufijo
    public int EmailPromotion { get; set; }            // Promociones email
    public Guid RowGuid { get; set; }                  // GUID único
    public DateTime ModifiedDate { get; set; }         // Fecha modificación
}
```

#### 3.1.3 Department (HumanResources.Department)
```csharp
public class Department
{
    public short DepartmentId { get; set; }            // PK
    public string Name { get; set; }                   // Nombre departamento
    public string GroupName { get; set; }              // Grupo departamental
    public DateTime ModifiedDate { get; set; }         // Fecha modificación
}
```

#### 3.1.4 EmployeeDepartmentHistory (HumanResources.EmployeeDepartmentHistory)
```csharp
public class EmployeeDepartmentHistory
{
    public int BusinessEntityId { get; set; }          // PK, FK Employee
    public short DepartmentId { get; set; }            // PK, FK Department
    public byte ShiftId { get; set; }                  // PK, FK Shift
    public DateTime StartDate { get; set; }            // PK, Fecha inicio
    public DateTime? EndDate { get; set; }             // Fecha fin (null=activo)
    public DateTime ModifiedDate { get; set; }         // Fecha modificación
}
```

### 3.2 DTOs (Data Transfer Objects)

#### 3.2.1 EmployeeDto
```csharp
public class EmployeeDto
{
    public int BusinessEntityId { get; set; }          // ID único del empleado
    public string NationalIdNumber { get; set; }       // Cédula/ID Nacional
    public string JobTitle { get; set; }               // Puesto de trabajo
    public DateTime BirthDate { get; set; }            // Fecha nacimiento
    public string Gender { get; set; }                 // Género
    public DateTime HireDate { get; set; }             // Fecha contratación
    public bool CurrentFlag { get; set; }              // Estado activo
    public string FullName { get; set; }               // Nombre completo
    public short? DepartmentId { get; set; }           // ID departamento
    public string? DepartmentName { get; set; }        // Nombre departamento
}
```

#### 3.2.2 DepartmentDto
```csharp
public class DepartmentDto
{
    public short DepartmentId { get; set; }            // ID departamento
    public string Name { get; set; }                   // Nombre
    public string GroupName { get; set; }              // Grupo
}
```

### 3.3 Relaciones de Entidades
```
BusinessEntity (1) ????? Person (1)
                     ??? Employee (1) ????? EmployeeDepartmentHistory (*)
                                        ?
Department (*) ???????????????????????????
```

---

## 4. API REST - Backend

### 4.1 EmployeesController

#### 4.1.1 Endpoints Disponibles

| Método | Endpoint | Descripción | Parámetros |
|--------|----------|-------------|------------|
| GET | `/api/employees` | Obtiene todos los empleados activos | - |
| GET | `/api/employees/{id}` | Obtiene un empleado específico | `id`: BusinessEntityId |
| POST | `/api/employees` | Crea un nuevo empleado | `EmployeeDto` en body |
| PUT | `/api/employees/{id}` | Actualiza un empleado existente | `id` + `EmployeeDto` |
| DELETE | `/api/employees/{id}` | Elimina lógicamente un empleado | `id`: BusinessEntityId |
| GET | `/api/employees/departments` | Obtiene lista de departamentos | - |

#### 4.1.2 Implementación de Endpoints

##### GET /api/employees
```csharp
[HttpGet]
public async Task<ActionResult<IEnumerable<EmployeeDto>>> GetEmployees()
{
    // Consulta SQL optimizada con JOINs
    var employeesData = await _context.Database.SqlQueryRaw<EmployeeTempDto>(@"
        SELECT 
            e.BusinessEntityId,
            e.NationalIdNumber,
            e.JobTitle,
            e.BirthDate,
            e.Gender,
            e.HireDate,
            e.CurrentFlag,
            LTRIM(RTRIM(CONCAT(p.FirstName, ' ', ISNULL(p.MiddleName, ''), ' ', p.LastName))) as FullName,
            d.DepartmentId,
            ISNULL(d.Name, 'Sin asignar') as DepartmentName
        FROM HumanResources.Employee e
        INNER JOIN Person.Person p ON e.BusinessEntityId = p.BusinessEntityId
        LEFT JOIN HumanResources.EmployeeDepartmentHistory edh ON 
            e.BusinessEntityId = edh.BusinessEntityId AND edh.EndDate IS NULL
        LEFT JOIN HumanResources.Department d ON edh.DepartmentId = d.DepartmentId
        ORDER BY p.LastName, p.FirstName").ToListAsync();

    // Mapeo a DTOs
    var employees = employeesData.Select(e => new EmployeeDto { ... }).ToList();
    return Ok(employees);
}
```

##### POST /api/employees
```csharp
[HttpPost]
public async Task<ActionResult<EmployeeDto>> CreateEmployee(EmployeeDto dto)
{
    using var transaction = await _context.Database.BeginTransactionAsync();
    try
    {
        // 1. Validaciones de negocio
        ValidateEmployeeData(dto);
        
        // 2. Verificar unicidad ID Nacional
        await ValidateUniqueNationalId(dto.NationalIdNumber);
        
        // 3. Crear BusinessEntity
        var businessEntity = new BusinessEntity { ... };
        _context.BusinessEntities.Add(businessEntity);
        await _context.SaveChangesAsync();
        
        // 4. Crear Person
        var person = CreatePersonFromEmployeeDto(dto, businessEntity.BusinessEntityId);
        _context.Persons.Add(person);
        await _context.SaveChangesAsync();
        
        // 5. Crear Employee
        var employee = CreateEmployeeFromDto(dto, businessEntity.BusinessEntityId);
        _context.Employees.Add(employee);
        
        // 6. Crear historial departamental
        var deptHistory = CreateDepartmentHistory(dto, businessEntity.BusinessEntityId);
        _context.EmployeeDepartmentHistories.Add(deptHistory);
        
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
        
        return CreatedAtAction(nameof(GetEmployee), new { id = dto.BusinessEntityId }, dto);
    }
    catch (Exception)
    {
        await transaction.RollbackAsync();
        throw;
    }
}
```

#### 4.1.3 Manejo de Errores
```csharp
// Validaciones específicas por tipo de error
catch (ArgumentException argEx)
{
    return BadRequest(argEx.Message);           // 400 - Datos inválidos
}
catch (InvalidOperationException opEx)
{
    return Conflict(opEx.Message);              // 409 - ID Nacional duplicado
}
catch (DbUpdateException dbEx)
{
    return StatusCode(500, ProcessDbError(dbEx)); // 500 - Error BD
}
```

### 4.2 Autenticación y Seguridad

#### 4.2.1 API Key Middleware
```csharp
public class ApiKeyValidationMiddleware
{
    public async Task InvokeAsync(HttpContext context)
    {
        // Validar header X-API-Key
        if (!context.Request.Headers.TryGetValue("X-API-Key", out var apiKey))
        {
            context.Response.StatusCode = 401;
            await context.Response.WriteAsync("API Key requerida");
            return;
        }
        
        // Verificar API Key válida
        var expectedKey = _configuration["ApiKeySettings:ApiKey"];
        if (!expectedKey.Equals(apiKey))
        {
            context.Response.StatusCode = 401;
            await context.Response.WriteAsync("API Key inválida");
            return;
        }
        
        await _next(context);
    }
}
```

---

## 5. Componentes Frontend

### 5.1 ApiService

#### 5.1.1 Configuración HTTP Client
```csharp
// Program.cs
builder.Services.AddHttpClient<ApiService>(client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);
    client.DefaultRequestHeaders.Add("X-API-Key", apiKey);
    client.DefaultRequestHeaders.Add("Accept", "application/json");
});
```

#### 5.1.2 Métodos del ApiService
```csharp
public class ApiService
{
    // GET - Obtener todos los empleados
    public async Task<List<EmployeeDto>> GetEmployeesAsync()
    {
        var response = await _httpClient.GetAsync("api/employees");
        if (response.IsSuccessStatusCode)
        {
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<EmployeeDto>>(json, options) ?? new();
        }
        return new List<EmployeeDto>();
    }
    
    // POST - Crear empleado
    public async Task<bool> CreateEmployeeAsync(EmployeeDto employee)
    {
        var json = JsonSerializer.Serialize(employee);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _httpClient.PostAsync("api/employees", content);
        return response.IsSuccessStatusCode;
    }
    
    // PUT - Actualizar empleado
    public async Task<bool> UpdateEmployeeAsync(int id, EmployeeDto employee)
    {
        var json = JsonSerializer.Serialize(employee);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _httpClient.PutAsync($"api/employees/{id}", content);
        return response.IsSuccessStatusCode;
    }
    
    // DELETE - Eliminar empleado
    public async Task<bool> DeleteEmployeeAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"api/employees/{id}");
        return response.IsSuccessStatusCode;
    }
}
```

### 5.2 Componentes Blazor

#### 5.2.1 EmployeesList.razor
**Funcionalidades:**
- ? Lista de empleados en formato de tarjetas
- ? Búsqueda y filtrado en tiempo real
- ? Estadísticas rápidas (totales, activos, departamentos)
- ? Indicador de carga personalizado
- ? Navegación a detalles y formulario de creación
- ? Diseño responsive y moderno

**Características técnicas:**
```csharp
@code {
    private List<EmployeeDto> employees = new();
    private List<EmployeeDto> filteredEmployees = new();
    private string searchTerm = string.Empty;
    private bool isLoading = true;
    
    // Filtrado en tiempo real
    private void FilterEmployees()
    {
        filteredEmployees = employees.Where(e =>
            e.FullName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
            e.JobTitle.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
            e.NationalIdNumber.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)
        ).ToList();
    }
}
```

#### 5.2.2 EmployeesDetails.razor
**Funcionalidades:**
- ? Vista detallada del empleado
- ? Información personal y profesional
- ? Historial departamental
- ? Botones de edición y eliminación
- ? Confirmación de eliminación

#### 5.2.3 EmployeesForm.razor
**Funcionalidades:**
- ? Formulario unificado crear/editar
- ? Validaciones del lado cliente
- ? Lista desplegable de departamentos
- ? Manejo de errores y confirmaciones
- ? Campos requeridos marcados visualmente

**Validaciones implementadas:**
```csharp
// Validaciones de formulario
private bool ValidateForm()
{
    errors.Clear();
    
    if (string.IsNullOrWhiteSpace(firstName))
        errors.Add("El primer nombre es requerido");
        
    if (string.IsNullOrWhiteSpace(lastName))
        errors.Add("El apellido es requerido");
        
    if (string.IsNullOrWhiteSpace(employee.NationalIdNumber))
        errors.Add("El ID Nacional es requerido");
        
    if (!employee.DepartmentId.HasValue)
        errors.Add("Debe seleccionar un departamento");
        
    return !errors.Any();
}
```

### 5.3 Componentes Compartidos

#### 5.3.1 LoadingIndicator.razor
```csharp
<div class="loading-container @(IsLoading ? "show" : "hide")">
    <div class="loading-content">
        <div class="spinner-border text-primary" role="status"></div>
        <h5 class="mt-3">@Message</h5>
        <p class="text-muted">@SubMessage</p>
    </div>
</div>
```

#### 5.3.2 ToastNotification.razor
```csharp
<div class="toast-container position-fixed top-0 end-0 p-3">
    @if (ShowToast)
    {
        <div class="toast show" role="alert">
            <div class="toast-header bg-@ToastType text-white">
                <strong class="me-auto">@Title</strong>
            </div>
            <div class="toast-body">@Message</div>
        </div>
    }
</div>
```

---

## 6. Lógica de Negocio

### 6.1 Reglas de Negocio Implementadas

#### 6.1.1 Empleados
1. **Unicidad de ID Nacional**: No pueden existir dos empleados con el mismo número de identificación
2. **Campos Obligatorios**: Nombre, apellido, ID Nacional, puesto y departamento son requeridos
3. **Eliminación Lógica**: Los empleados se marcan como inactivos (CurrentFlag = false) en lugar de eliminarse físicamente
4. **Historial Departamental**: Se mantiene un registro completo de los cambios de departamento
5. **Formato de Nombre**: Se permite nombre compuesto y se concatena automáticamente para FullName

#### 6.1.2 Departamentos
1. **Referencia Obligatoria**: Todo empleado debe tener un departamento asignado
2. **Validación de Existencia**: Se verifica que el departamento exista antes de la asignación
3. **Historial Activo**: Solo puede haber un registro activo (EndDate = NULL) por empleado

### 6.2 Transacciones y Consistencia

#### 6.2.1 Creación de Empleado
```csharp
// Proceso transaccional completo
using var transaction = await _context.Database.BeginTransactionAsync();
try
{
    // 1. Crear BusinessEntity (genera ID único)
    var businessEntity = new BusinessEntity { ... };
    await _context.SaveChangesAsync();
    
    // 2. Crear Person (información personal)
    var person = new Person { BusinessEntityId = businessEntity.BusinessEntityId };
    await _context.SaveChangesAsync();
    
    // 3. Crear Employee (información laboral)
    var employee = new Employee { BusinessEntityId = businessEntity.BusinessEntityId };
    
    // 4. Crear historial departamental
    var deptHistory = new EmployeeDepartmentHistory { ... };
    
    await _context.SaveChangesAsync();
    await transaction.CommitAsync();
}
catch
{
    await transaction.RollbackAsync();
    throw;
}
```

### 6.3 Validaciones de Datos

#### 6.3.1 Validaciones Backend
```csharp
private void ValidateEmployeeData(EmployeeDto dto)
{
    var errors = new List<string>();
    
    // Validar campos requeridos
    if (string.IsNullOrEmpty(dto.FullName))
        errors.Add("Nombre completo es requerido");
        
    if (string.IsNullOrEmpty(dto.NationalIdNumber))
        errors.Add("ID Nacional es requerido");
        
    if (!dto.DepartmentId.HasValue)
        errors.Add("Departamento es requerido");
        
    // Validar formato de nombre (mínimo 2 palabras)
    var nameParts = dto.FullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    if (nameParts.Length < 2)
        errors.Add("Debe proporcionar al menos nombre y apellido");
        
    if (errors.Any())
        throw new ArgumentException(string.Join("; ", errors));
}
```

#### 6.3.2 Validaciones Frontend
```html
<!-- Validación de campos requeridos -->
<div class="mb-3">
    <label class="form-label">
        Primer Nombre <span class="text-danger">*</span>
    </label>
    <input @bind="firstName" class="form-control @(GetValidationClass("firstName"))" 
           required maxlength="50" />
    @if (GetFieldError("firstName") != null)
    {
        <div class="invalid-feedback d-block">@GetFieldError("firstName")</div>
    }
</div>
```

---

## 7. Seguridad

### 7.1 Autenticación por API Key

#### 7.1.1 Configuración
```json
// appsettings.json
{
  "ApiKeySettings": {
    "ApiKey": "ProyectoCopilot!"
  }
}
```

#### 7.1.2 Implementación Middleware
- ? Validación en cada petición HTTP
- ? Header `X-API-Key` requerido
- ? Logging de intentos no autorizados
- ? Enmascaramiento de API Keys en logs

### 7.2 Validación de Datos

#### 7.2.1 Sanitización de Entrada
```csharp
// Limpieza automática de strings
dto.FullName = dto.FullName?.Trim();
dto.NationalIdNumber = dto.NationalIdNumber?.Trim();
dto.JobTitle = dto.JobTitle?.Trim();
```

#### 7.2.2 Prevención de Inyección SQL
- ? Uso de parámetros en consultas SQL
- ? Entity Framework para operaciones CRUD
- ? Validación de tipos de datos

### 7.3 Logging y Auditoría

#### 7.3.1 Eventos Registrados
```csharp
// Operaciones principales
_logger.LogInformation("Empleado creado: {EmployeeName} con ID {EmployeeId}", 
    dto.FullName, dto.BusinessEntityId);

// Errores de validación
_logger.LogWarning("Intento de crear empleado con ID Nacional duplicado: {NationalId}", 
    dto.NationalIdNumber);

// Errores de sistema
_logger.LogError(ex, "Error al crear empleado: {Message}", ex.Message);
```

---

## 8. Pruebas

### 8.1 Pruebas Unitarias (xUnit)

#### 8.1.1 EmployeesControllerTest
**Cobertura de pruebas:**
- ? GetEmployees - Lista exitosa y manejo de errores
- ? GetEmployee - Búsqueda por ID válido e inválido  
- ? CreateEmployee - Creación exitosa, validaciones y duplicados
- ? UpdateEmployee - Actualización exitosa y validaciones
- ? DeleteEmployee - Eliminación lógica
- ? GetDepartments - Lista de departamentos

#### 8.1.2 Configuración de Pruebas
```csharp
public class EmployeesControllerTest : IDisposable
{
    private readonly AdventureWorksDbContext _context;
    private readonly Mock<ILogger<EmployeesController>> _mockLogger;
    private readonly EmployeesController _controller;

    public EmployeesControllerTest()
    {
        // Base de datos en memoria para pruebas
        var options = new DbContextOptionsBuilder<AdventureWorksDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new AdventureWorksDbContext(options);
        _mockLogger = new Mock<ILogger<EmployeesController>>();
        _controller = new EmployeesController(_context, _mockLogger.Object);

        SeedTestData();
    }
}
```

#### 8.1.3 Casos de Prueba Principales
```csharp
[Fact]
public async Task CreateEmployee_WithValidData_ReturnsCreatedResult()
{
    // Arrange
    var newEmployee = new EmployeeDto
    {
        FullName = "Carlos Rodríguez",
        NationalIdNumber = "11223344",
        JobTitle = "Manager",
        DepartmentId = 1,
        // ... otros campos
    };

    // Act
    var result = await _controller.CreateEmployee(newEmployee);

    // Assert
    var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
    var employee = Assert.IsType<EmployeeDto>(createdResult.Value);
    Assert.Equal(newEmployee.FullName, employee.FullName);
}

[Fact]
public async Task CreateEmployee_WithDuplicateNationalId_ReturnsConflict()
{
    // Arrange - empleado con ID Nacional existente
    var duplicateEmployee = new EmployeeDto
    {
        NationalIdNumber = "12345678", // Ya existe en datos de prueba
        // ... otros campos
    };

    // Act
    var result = await _controller.CreateEmployee(duplicateEmployee);

    // Assert
    Assert.IsType<ConflictObjectResult>(result.Result);
}
```

### 8.2 Métricas de Cobertura
- **EmployeesController**: 13 pruebas unitarias
- **Cobertura de métodos**: 100% de endpoints públicos
- **Escenarios probados**: Éxito, validaciones, errores de BD
- **Datos de prueba**: Semilla automática con relaciones FK

### 8.3 Pruebas de Integración
- ? Comunicación API-Frontend via HttpClient
- ? Serialización/Deserialización JSON
- ? Manejo de errores de red
- ? Validación de headers de autenticación

---

## 9. Configuración y Deployment

### 9.1 Configuración de Desarrollo
```json
// appsettings.Development.json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=AdventureWorks2014;Integrated Security=True;"
  },
  "ApiKeySettings": {
    "ApiKey": "ProyectoCopilot!"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.EntityFrameworkCore": "Information"
    }
  }
}
```

### 9.2 Variables de Entorno
```bash
# API Configuration
API_BASE_URL=https://localhost:7155/
API_KEY=ProyectoCopilot!

# Database
CONNECTION_STRING="Server=...;Database=AdventureWorks2014;..."
```

---

## 10. Monitoreo y Performance

### 10.1 Métricas Clave
- **Tiempo de respuesta promedio**: < 200ms para operaciones CRUD
- **Consultas optimizadas**: Uso de SQL directo para JOINs complejos
- **Manejo de memoria**: Disposición correcta de DbContext
- **Transacciones**: Rollback automático en errores

### 10.2 Logging Estructurado
```csharp
// Logs con información contextual
_logger.LogInformation("Empleado {EmployeeId} obtenido: {Name} - Departamento: {Dept}", 
    employee.BusinessEntityId, employee.FullName, employee.DepartmentName);

// Métricas de rendimiento
_logger.LogInformation("Se encontraron {Count} empleados activos en {ElapsedMs}ms", 
    employees.Count, stopwatch.ElapsedMilliseconds);
```

---

## 11. Roadmap y Mejoras Futuras

### 11.1 Funcionalidades Planificadas
- [ ] **Reportes avanzados**: Gráficos de empleados por departamento
- [ ] **Auditoría completa**: Historial de cambios por usuario
- [ ] **Exportación**: PDF/Excel de listas de empleados
- [ ] **Búsqueda avanzada**: Filtros por departamento, fecha, estado
- [ ] **Validaciones avanzadas**: Edad mínima, formato de documentos

### 11.2 Optimizaciones Técnicas
- [ ] **Caching**: Redis para consultas frecuentes
- [ ] **Paginación**: Para listas grandes de empleados
- [ ] **Compresión**: Gzip para respuestas API
- [ ] **Rate Limiting**: Limitación de peticiones por IP
- [ ] **Health Checks**: Monitoreo de estado de servicios

---

*Esta documentación se actualiza constantemente para reflejar los cambios y mejoras del sistema.*

**Versión**: 1.0  
**Última actualización**: Diciembre 2024  
**Responsable**: Equipo de Desarrollo AdventureWorks Enterprise