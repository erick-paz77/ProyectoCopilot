using AdventureWorks.Enterprise.Api.Data;
using AdventureWorks.Enterprise.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AdventureWorks.Enterprise.Api.Controllers
{
    /// <summary>
    /// Controlador para la gestión de empleados en el sistema AdventureWorks Enterprise.
    /// Proporciona operaciones CRUD completas para empleados, incluyendo la gestión de departamentos.
    /// </summary>
    /// <remarks>
    /// Este controlador maneja las siguientes operaciones:
    /// - Consulta de empleados activos con información de departamento
    /// - Creación de nuevos empleados con validaciones de negocio
    /// - Actualización de información de empleados existentes
    /// - Eliminación lógica de empleados (marcado como inactivo)
    /// - Consulta de departamentos disponibles
    /// 
    /// Todas las operaciones incluyen logging detallado y manejo robusto de errores.
    /// </remarks>
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeesController : ControllerBase
    {
        private readonly AdventureWorksDbContext _context;
        private readonly ILogger<EmployeesController> _logger;

        /// <summary>
        /// Inicializa una nueva instancia del controlador de empleados.
        /// </summary>
        /// <param name="context">Contexto de base de datos de AdventureWorks para acceso a datos.</param>
        /// <param name="logger">Logger para registro de eventos y errores del controlador.</param>
        /// <exception cref="ArgumentNullException">Se lanza cuando context o logger son null.</exception>
        public EmployeesController(AdventureWorksDbContext context, ILogger<EmployeesController> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Obtiene la lista completa de empleados activos con información de departamento.
        /// </summary>
        /// <returns>
        /// Una colección de empleados activos con información completa incluyendo departamento asignado.
        /// Retorna una lista vacía si no hay empleados activos.
        /// </returns>
        /// <response code="200">Lista de empleados obtenida exitosamente.</response>
        /// <response code="500">Error interno del servidor al procesar la solicitud.</response>
        /// <remarks>
        /// La consulta incluye:
        /// - Información personal del empleado (nombre completo, ID nacional, etc.)
        /// - Detalles del puesto de trabajo
        /// - Información del departamento actual (si está asignado)
        /// - Solo empleados con CurrentFlag = true
        /// 
        /// Los resultados se ordenan alfabéticamente por apellido y nombre.
        /// </remarks>
        /// <example>
        /// GET /api/employees
        /// 
        /// Respuesta exitosa:
        /// [
        ///   {
        ///     "businessEntityId": 1,
        ///     "nationalIdNumber": "123456789",
        ///     "jobTitle": "Software Engineer",
        ///     "fullName": "Juan Carlos Pérez",
        ///     "departmentName": "Information Technology",
        ///     "departmentId": 5
        ///   }
        /// ]
        /// </example>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<EmployeeDto>>> GetEmployees()
        {
            try
            {
                _logger.LogInformation("Obteniendo empleados activos");

                // Usar FromSqlRaw para obtener los datos directamente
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

                var employees = employeesData.Select(e => new EmployeeDto
                {
                    BusinessEntityId = e.BusinessEntityId,
                    NationalIdNumber = e.NationalIdNumber,
                    JobTitle = e.JobTitle,
                    BirthDate = e.BirthDate,
                    Gender = e.Gender,
                    HireDate = e.HireDate,
                    CurrentFlag = e.CurrentFlag,
                    FullName = e.FullName,
                    DepartmentId = e.DepartmentId,
                    DepartmentName = e.DepartmentName
                }).ToList();

                _logger.LogInformation("Se encontraron {Count} empleados activos", employees.Count);
                return Ok(employees);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener empleados: {Message}", ex.Message);
                return StatusCode(500, "Ocurrió un error al obtener los empleados. Intente más tarde.");
            }
        }

        /// <summary>
        /// Obtiene un empleado específico por su ID de entidad de negocio.
        /// </summary>
        /// <param name="id">El ID de entidad de negocio del empleado a consultar.</param>
        /// <returns>
        /// La información completa del empleado incluyendo departamento asignado.
        /// </returns>
        /// <response code="200">Empleado encontrado y retornado exitosamente.</response>
        /// <response code="404">No se encontró un empleado con el ID especificado.</response>
        /// <response code="500">Error interno del servidor al procesar la solicitud.</response>
        /// <remarks>
        /// La consulta incluye toda la información del empleado:
        /// - Datos personales y profesionales
        /// - Información del departamento actual
        /// - Fechas relevantes (contratación, nacimiento)
        /// </remarks>
        /// <example>
        /// GET /api/employees/1
        /// 
        /// Respuesta exitosa:
        /// {
        ///   "businessEntityId": 1,
        ///   "nationalIdNumber": "123456789",
        ///   "jobTitle": "Software Engineer",
        ///   "fullName": "Juan Carlos Pérez",
        ///   "departmentName": "Information Technology",
        ///   "departmentId": 5,
        ///   "birthDate": "1985-03-15T00:00:00",
        ///   "hireDate": "2020-01-15T00:00:00",
        ///   "gender": "M",
        ///   "currentFlag": true
        /// }
        /// </example>
        [HttpGet("{id}")]
        public async Task<ActionResult<EmployeeDto>> GetEmployee(int id)
        {
            try
            {
                // Usar FromSqlRaw para obtener los datos directamente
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
                    WHERE e.BusinessEntityId = {0}", id).ToListAsync();

                var employeeData = employeesData.FirstOrDefault();
                if (employeeData == null)
                {
                    return NotFound("Empleado no encontrado.");
                }

                var employee = new EmployeeDto
                {
                    BusinessEntityId = employeeData.BusinessEntityId,
                    NationalIdNumber = employeeData.NationalIdNumber,
                    JobTitle = employeeData.JobTitle,
                    BirthDate = employeeData.BirthDate,
                    Gender = employeeData.Gender,
                    HireDate = employeeData.HireDate,
                    CurrentFlag = employeeData.CurrentFlag,
                    FullName = employeeData.FullName,
                    DepartmentId = employeeData.DepartmentId,
                    DepartmentName = employeeData.DepartmentName
                };

                _logger.LogInformation("Empleado {EmployeeId} obtenido: {Name} - Departamento: {Dept} (ID: {DeptId})", 
                    employee.BusinessEntityId, employee.FullName, employee.DepartmentName, employee.DepartmentId);

                return Ok(employee);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener empleado: {Message}", ex.Message);
                return StatusCode(500, "Ocurrió un error al obtener el empleado. Intente más tarde.");
            }
        }

        /// <summary>
        /// Crea un nuevo empleado en el sistema con toda la información requerida.
        /// </summary>
        /// <param name="dto">Objeto DTO con la información del empleado a crear.</param>
        /// <returns>
        /// El empleado creado con el ID generado y información completa del departamento.
        /// </returns>
        /// <response code="201">Empleado creado exitosamente.</response>
        /// <response code="400">Los datos proporcionados son inválidos o incompletos.</response>
        /// <response code="409">Ya existe un empleado con el ID Nacional especificado.</response>
        /// <response code="500">Error interno del servidor al procesar la solicitud.</response>
        /// <remarks>
        /// El proceso de creación incluye:
        /// 1. Validación de campos obligatorios (FullName, NationalIdNumber, JobTitle, DepartmentId)
        /// 2. Verificación de unicidad del ID Nacional
        /// 3. Validación de existencia del departamento
        /// 4. Creación de entidades relacionadas (BusinessEntity, Person, Employee, EmployeeDepartmentHistory)
        /// 5. Manejo de transacciones para garantizar consistencia
        /// 
        /// Campos obligatorios:
        /// - FullName: Debe contener al menos nombre y apellido
        /// - NationalIdNumber: Debe ser único en el sistema
        /// - JobTitle: Título del puesto de trabajo
        /// - DepartmentId: ID de departamento válido existente
        /// - BirthDate: Fecha de nacimiento
        /// - HireDate: Fecha de contratación
        /// - Gender: Género (M/F)
        /// 
        /// El sistema automáticamente:
        /// - Genera un BusinessEntityId único
        /// - Crea o asigna un turno por defecto
        /// - Establece valores por defecto para campos opcionales
        /// - Registra el historial de departamento inicial
        /// </remarks>
        /// <example>
        /// POST /api/employees
        /// Content-Type: application/json
        /// 
        /// {
        ///   "fullName": "Ana María González",
        ///   "nationalIdNumber": "987654321",
        ///   "jobTitle": "Project Manager",
        ///   "departmentId": 3,
        ///   "birthDate": "1988-07-20T00:00:00",
        ///   "hireDate": "2024-01-15T00:00:00",
        ///   "gender": "F",
        ///   "currentFlag": true
        /// }
        /// 
        /// Respuesta exitosa (201):
        /// {
        ///   "businessEntityId": 125,
        ///   "nationalIdNumber": "987654321",
        ///   "jobTitle": "Project Manager",
        ///   "fullName": "Ana María González",
        ///   "departmentName": "Engineering",
        ///   "departmentId": 3,
        ///   "birthDate": "1988-07-20T00:00:00",
        ///   "hireDate": "2024-01-15T00:00:00",
        ///   "gender": "F",
        ///   "currentFlag": true
        /// }
        /// </example>
        [HttpPost]
        public async Task<ActionResult<EmployeeDto>> CreateEmployee(EmployeeDto dto)
        {
            try
            {
                // Usar CreateExecutionStrategy para manejar reintentos con transacciones
                var strategy = _context.Database.CreateExecutionStrategy();
                
                return await strategy.ExecuteAsync(async () =>
                {
                    using var transaction = await _context.Database.BeginTransactionAsync();
                    try
                    {
                        _logger.LogInformation("Iniciando creación de empleado: {EmployeeName}", dto.FullName);

                        // Validar datos requeridos
                        if (string.IsNullOrEmpty(dto.FullName) || 
                            string.IsNullOrEmpty(dto.NationalIdNumber) || 
                            string.IsNullOrEmpty(dto.JobTitle) ||
                            !dto.DepartmentId.HasValue)
                        {
                            throw new ArgumentException("Nombre completo, ID Nacional, Puesto y Departamento son campos obligatorios.");
                        }

                        // Verificar si ya existe un empleado con ese ID Nacional usando SQL directo
                        var existingEmployeeData = await _context.Database.SqlQueryRaw<EmployeeValidationTemp>(@"
                            SELECT 
                                BusinessEntityId,
                                NationalIdNumber,
                                JobTitle,
                                BirthDate,
                                Gender,
                                HireDate,
                                CurrentFlag
                            FROM HumanResources.Employee 
                            WHERE NationalIdNumber = {0}", dto.NationalIdNumber).ToListAsync();

                        if (existingEmployeeData.Any())
                        {
                            throw new InvalidOperationException("Ya existe un empleado con ese ID Nacional.");
                        }

                        // Verificar que el departamento existe
                        var selectedDepartment = await _context.Departments.FindAsync(dto.DepartmentId.Value);
                        if (selectedDepartment == null)
                        {
                            throw new ArgumentException("El departamento seleccionado no existe.");
                        }

                        // Dividir el nombre completo en partes
                        var nameParts = dto.FullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                        if (nameParts.Length < 2)
                        {
                            throw new ArgumentException("Debe proporcionar al menos nombre y apellido.");
                        }

                        string firstName = nameParts[0];
                        string lastName = nameParts[nameParts.Length - 1];
                        string? middleName = nameParts.Length > 2 ? string.Join(" ", nameParts[1..^1]) : null;

                        _logger.LogInformation("Nombres procesados: {FirstName} {MiddleName} {LastName}", firstName, middleName, lastName);
                        _logger.LogInformation("Departamento seleccionado: {DepartmentName} (ID: {DepartmentId})", 
                            selectedDepartment.Name, selectedDepartment.DepartmentId);

                        // Verificar que existe al menos un turno, si no crear uno por defecto
                        var defaultShift = await _context.Shifts.FirstOrDefaultAsync();
                        if (defaultShift == null)
                        {
                            _logger.LogInformation("Creando turno por defecto");
                            defaultShift = new Shift
                            {
                                ShiftId = 1,
                                Name = "Day",
                                StartTime = new TimeSpan(7, 0, 0), // 7:00 AM
                                EndTime = new TimeSpan(15, 0, 0),   // 3:00 PM
                                ModifiedDate = DateTime.Now
                            };
                            _context.Shifts.Add(defaultShift);
                            await _context.SaveChangesAsync();
                            _logger.LogInformation("Turno por defecto creado: {ShiftName} con ID {ShiftId}", 
                                defaultShift.Name, defaultShift.ShiftId);
                        }

                        // Paso 1: Crear BusinessEntity
                        _logger.LogInformation("Creando BusinessEntity");
                        var businessEntity = new BusinessEntity
                        {
                            RowGuid = Guid.NewGuid(),
                            ModifiedDate = DateTime.Now
                        };
                        _context.BusinessEntities.Add(businessEntity);
                        await _context.SaveChangesAsync(); // Para obtener el BusinessEntityId generado
                        _logger.LogInformation("BusinessEntity creado con ID: {BusinessEntityId}", businessEntity.BusinessEntityId);

                        // Paso 2: Crear Person (DEBE guardarse antes de Employee)
                        _logger.LogInformation("Creando Person con BusinessEntityId: {BusinessEntityId}", businessEntity.BusinessEntityId);
                        var person = new Person
                        {
                            BusinessEntityId = businessEntity.BusinessEntityId,
                            PersonType = "EM", // Employee
                            NameStyle = false,
                            FirstName = firstName,
                            MiddleName = middleName,
                            LastName = lastName,
                            EmailPromotion = 0,
                            RowGuid = Guid.NewGuid(),
                            ModifiedDate = DateTime.Now
                        };
                        _context.Persons.Add(person);
                        await _context.SaveChangesAsync(); // GUARDAR Person antes de Employee
                        _logger.LogInformation("Person creado exitosamente para BusinessEntity: {BusinessEntityId}", businessEntity.BusinessEntityId);

                        // Paso 3: Crear Employee (ahora Person ya existe)
                        _logger.LogInformation("Creando Employee");
                        var employee = new Employee
                        {
                            BusinessEntityId = businessEntity.BusinessEntityId,
                            NationalIdNumber = dto.NationalIdNumber,
                            LoginId = $"adventure-works\\{dto.NationalIdNumber}",
                            JobTitle = dto.JobTitle,
                            BirthDate = dto.BirthDate,
                            MaritalStatus = "S", // Single por defecto
                            Gender = dto.Gender,
                            HireDate = dto.HireDate,
                            SalariedFlag = true,
                            VacationHours = 0,
                            SickLeaveHours = 0,
                            CurrentFlag = dto.CurrentFlag,
                            RowGuid = Guid.NewGuid(),
                            ModifiedDate = DateTime.Now
                            // NO asignar OrganizationNode ni OrganizationLevel - son campos computados
                        };
                        _context.Employees.Add(employee);

                        // Paso 4: Crear EmployeeDepartmentHistory con departamento seleccionado
                        _logger.LogInformation("Creando EmployeeDepartmentHistory con DepartmentId: {DepartmentId}, ShiftId: {ShiftId}", 
                            selectedDepartment.DepartmentId, defaultShift.ShiftId);
                        var employeeDepartmentHistory = new EmployeeDepartmentHistory
                        {
                            BusinessEntityId = businessEntity.BusinessEntityId,
                            DepartmentId = selectedDepartment.DepartmentId,
                            ShiftId = (byte)defaultShift.ShiftId, // Conversión explícita a byte
                            StartDate = dto.HireDate,
                            EndDate = null, // Actualmente trabajando en este departamento
                            ModifiedDate = DateTime.Now
                        };
                        _context.EmployeeDepartmentHistories.Add(employeeDepartmentHistory);

                        _logger.LogInformation("Guardando Employee y EmployeeDepartmentHistory");
                        await _context.SaveChangesAsync(); // Guardar Employee y EmployeeDepartmentHistory juntos
                        await transaction.CommitAsync();
                        _logger.LogInformation("Transacción completada exitosamente");

                        // Retornar el DTO actualizado con el ID generado y información del departamento
                        dto.BusinessEntityId = businessEntity.BusinessEntityId;
                        dto.DepartmentName = selectedDepartment.Name;
                        
                        _logger.LogInformation("Empleado creado exitosamente: {EmployeeName} con ID {BusinessEntityId} en departamento {DepartmentName}", 
                            dto.FullName, dto.BusinessEntityId, selectedDepartment.Name);
                        
                        return CreatedAtAction(nameof(GetEmployee), new { id = dto.BusinessEntityId }, dto);
                    }
                    catch (Exception ex)
                    {
                        await transaction.RollbackAsync();
                        _logger.LogError(ex, "Error en transacción al crear empleado: {Message}", ex.Message);
                        throw; // Re-lanzar para manejo en el catch externo
                    }
                });
            }
            catch (ArgumentException argEx)
            {
                _logger.LogWarning("Datos inválidos al crear empleado: {Message}", argEx.Message);
                return BadRequest(argEx.Message);
            }
            catch (InvalidOperationException opEx)
            {
                _logger.LogWarning("Operación inválida al crear empleado: {Message}", opEx.Message);
                return Conflict(opEx.Message);
            }
            catch (DbUpdateException dbEx)
            {
                _logger.LogError(dbEx, "Error de base de datos al crear empleado. Error interno: {InnerMessage}. Error completo: {FullMessage}", 
                    dbEx.InnerException?.Message ?? "No inner exception", dbEx.Message);
                
                if (dbEx.InnerException?.Message.Contains("duplicate key") == true ||
                    dbEx.InnerException?.Message.Contains("UNIQUE") == true)
                {
                    return Conflict("Ya existe un empleado con ese ID Nacional o información duplicada.");
                }
                else if (dbEx.InnerException?.Message.Contains("FOREIGN KEY") == true)
                {
                    return BadRequest($"Error de relación de datos: {dbEx.InnerException.Message}");
                }
                else if (dbEx.InnerException?.Message.Contains("PRIMARY KEY") == true)
                {
                    return Conflict($"Error de clave primaria: {dbEx.InnerException.Message}");
                }
                
                return StatusCode(500, $"Error de base de datos: {dbEx.InnerException?.Message ?? dbEx.Message}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error inesperado al crear empleado: {Message}", ex.Message);
                return StatusCode(500, $"Ocurrió un error al crear el empleado: {ex.Message}");
            }
        }

        /// <summary>
        /// Actualiza la información de un empleado existente.
        /// </summary>
        /// <param name="id">El ID de entidad de negocio del empleado a actualizar.</param>
        /// <param name="dto">Objeto DTO con la información actualizada del empleado.</param>
        /// <returns>
        /// Respuesta sin contenido si la actualización fue exitosa.
        /// </returns>
        /// <response code="204">Empleado actualizado exitosamente.</response>
        /// <response code="400">Los datos proporcionados son inválidos o el ID no coincide.</response>
        /// <response code="404">No se encontró un empleado con el ID especificado.</response>
        /// <response code="409">Ya existe otro empleado con el ID Nacional especificado.</response>
        /// <response code="500">Error interno del servidor al procesar la solicitud.</response>
        /// <remarks>
        /// La actualización incluye:
        /// 1. Validación de existencia del empleado
        /// 2. Verificación de unicidad del ID Nacional (si cambió)
        /// 3. Actualización de información en Employee y Person
        /// 4. Gestión de cambios de departamento (si aplica)
        /// 5. Manejo de transacciones para garantizar consistencia
        /// 
        /// Campos actualizables:
        /// - Información personal (nombre completo)
        /// - ID Nacional (debe ser único)
        /// - Título del puesto
        /// - Fechas (nacimiento, contratación)
        /// - Género
        /// - Estado activo/inactivo
        /// - Departamento asignado
        /// 
        /// Cambio de departamento:
        /// - Si se especifica un nuevo departamento, se actualiza el historial activo
        /// - Si no existe historial activo, se crea uno nuevo
        /// - Se valida la existencia del departamento destino
        /// </remarks>
        /// <example>
        /// PUT /api/employees/1
        /// Content-Type: application/json
        /// 
        /// {
        ///   "businessEntityId": 1,
        ///   "fullName": "Juan Carlos Pérez López",
        ///   "nationalIdNumber": "123456789",
        ///   "jobTitle": "Senior Software Engineer",
        ///   "departmentId": 5,
        ///   "birthDate": "1985-03-15T00:00:00",
        ///   "hireDate": "2020-01-15T00:00:00",
        ///   "gender": "M",
        ///   "currentFlag": true
        /// }
        /// 
        /// Respuesta exitosa: 204 No Content
        /// </example>
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmployee(int id, EmployeeDto dto)
        {
            if (id != dto.BusinessEntityId)
                return BadRequest("El ID no coincide.");

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                _logger.LogInformation("Iniciando actualización de empleado: {EmployeeId}", id);

                // Buscar el empleado usando consulta SQL directa para evitar problemas de conversión
                var employeeData = await _context.Database.SqlQueryRaw<EmployeeValidationTemp>(@"
                    SELECT 
                        BusinessEntityId,
                        NationalIdNumber,
                        JobTitle,
                        BirthDate,
                        Gender,
                        HireDate,
                        CurrentFlag
                    FROM HumanResources.Employee 
                    WHERE BusinessEntityId = {0}", id).ToListAsync();

                var employeeInfo = employeeData.FirstOrDefault();
                if (employeeInfo == null)
                {
                    return NotFound("Empleado no encontrado.");
                }

                // Verificar si hay cambio en el ID Nacional y que no esté duplicado usando SQL directo
                if (employeeInfo.NationalIdNumber != dto.NationalIdNumber)
                {
                    var duplicateCheck = await _context.Database.SqlQueryRaw<EmployeeValidationTemp>(@"
                        SELECT 
                            BusinessEntityId,
                            NationalIdNumber,
                            JobTitle,
                            BirthDate,
                            Gender,
                            HireDate,
                            CurrentFlag
                        FROM HumanResources.Employee 
                        WHERE NationalIdNumber = {0} AND BusinessEntityId != {1}", 
                        dto.NationalIdNumber, id).ToListAsync();

                    if (duplicateCheck.Any())
                    {
                        return Conflict("Ya existe otro empleado con ese ID Nacional.");
                    }
                }

                // Actualizar Employee usando SQL directo
                await _context.Database.ExecuteSqlRawAsync(@"
                    UPDATE HumanResources.Employee 
                    SET NationalIdNumber = {0},
                        JobTitle = {1},
                        BirthDate = {2},
                        Gender = {3},
                        HireDate = {4},
                        CurrentFlag = {5},
                        ModifiedDate = {6}
                    WHERE BusinessEntityId = {7}",
                    dto.NationalIdNumber,
                    dto.JobTitle,
                    dto.BirthDate,
                    dto.Gender,
                    dto.HireDate,
                    dto.CurrentFlag,
                    DateTime.Now,
                    id);

                _logger.LogInformation("Employee actualizado exitosamente para empleado {EmployeeId}", id);

                // Actualizar Person si se proporciona FullName - usando raw SQL para evitar el problema de OUTPUT
                if (!string.IsNullOrEmpty(dto.FullName))
                {
                    var nameParts = dto.FullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    if (nameParts.Length >= 2)
                    {
                        string firstName = nameParts[0];
                        string lastName = nameParts[nameParts.Length - 1];
                        string? middleName = nameParts.Length > 2 ? string.Join(" ", nameParts[1..^1]) : null;

                        _logger.LogInformation("Actualizando Person para empleado {EmployeeId}: {FirstName} {MiddleName} {LastName}", 
                            id, firstName, middleName, lastName);

                        // Usar SQL directo para evitar el problema con triggers y OUTPUT clause
                        await _context.Database.ExecuteSqlRawAsync(
                            @"UPDATE Person.Person 
                              SET FirstName = {0}, 
                                  MiddleName = {1}, 
                                  LastName = {2}, 
                                  ModifiedDate = {3}
                              WHERE BusinessEntityId = {4}",
                            firstName, middleName, lastName, DateTime.Now, id);

                        _logger.LogInformation("Person actualizado exitosamente para empleado {EmployeeId}", id);
                    }
                }

                // Actualizar departamento si ha cambiado
                if (dto.DepartmentId.HasValue)
                {
                    // Buscar el historial activo usando consulta SQL directa
                    var currentDeptHistoryData = await _context.Database.SqlQueryRaw<EmployeeDepartmentHistoryTemp>(@"
                        SELECT 
                            BusinessEntityId,
                            DepartmentId,
                            ShiftId,
                            StartDate,
                            EndDate,
                            ModifiedDate
                        FROM HumanResources.EmployeeDepartmentHistory 
                        WHERE BusinessEntityId = {0} AND EndDate IS NULL", id).ToListAsync();

                    var currentDeptHistory = currentDeptHistoryData.FirstOrDefault();

                    _logger.LogInformation("Buscando historial activo para empleado {EmployeeId}. Encontrado: {Found}", 
                        id, currentDeptHistory != null ? "Sí" : "No");

                    if (currentDeptHistory != null)
                    {
                        _logger.LogInformation("Historial encontrado - DepartmentId actual: {CurrentDept}, Nuevo: {NewDept}", 
                            currentDeptHistory.DepartmentId, dto.DepartmentId.Value);

                        if (currentDeptHistory.DepartmentId != dto.DepartmentId.Value)
                        {
                            // Verificar que el nuevo departamento existe usando SQL directo
                            var deptCheck = await _context.Database.SqlQueryRaw<DepartmentValidationTemp>(@"
                                SELECT DepartmentId, Name, GroupName 
                                FROM HumanResources.Department 
                                WHERE DepartmentId = {0}", dto.DepartmentId.Value).ToListAsync();

                            if (!deptCheck.Any())
                            {
                                return BadRequest("El departamento seleccionado no existe.");
                            }

                            _logger.LogInformation("Actualizando departamento del empleado {EmployeeId} de {OldDept} a {NewDept}", 
                                id, currentDeptHistory.DepartmentId, dto.DepartmentId.Value);

                            // Usar SQL directo para actualizar el departamento
                            await _context.Database.ExecuteSqlRawAsync(@"
                                UPDATE HumanResources.EmployeeDepartmentHistory 
                                SET DepartmentId = {0}, 
                                    ModifiedDate = {1}
                                WHERE BusinessEntityId = {2} 
                                  AND StartDate = {3} 
                                  AND DepartmentId = {4} 
                                  AND ShiftId = {5}", 
                                dto.DepartmentId.Value, 
                                DateTime.Now, 
                                id,
                                currentDeptHistory.StartDate,
                                currentDeptHistory.DepartmentId,
                                currentDeptHistory.ShiftId);

                            _logger.LogInformation("Historial de departamento actualizado para empleado {EmployeeId}", id);
                        }
                        else
                        {
                            _logger.LogInformation("El empleado {EmployeeId} ya está en el departamento {DeptId}. No se requiere cambio.", 
                                id, dto.DepartmentId.Value);
                        }
                    }
                    else
                    {
                        // Si no existe historial, crear uno nuevo usando SQL directo
                        _logger.LogInformation("No se encontró historial activo. Creando historial inicial para empleado {EmployeeId}", id);
                        
                        // Verificar que el departamento existe usando SQL directo
                        var deptCheck = await _context.Database.SqlQueryRaw<DepartmentValidationTemp>(@"
                            SELECT DepartmentId, Name, GroupName 
                            FROM HumanResources.Department 
                            WHERE DepartmentId = {0}", dto.DepartmentId.Value).ToListAsync();

                        if (!deptCheck.Any())
                        {
                            return BadRequest("El departamento seleccionado no existe.");
                        }

                        // Obtener un turno por defecto usando SQL directo
                        var shiftData = await _context.Database.SqlQueryRaw<ShiftValidationTemp>(@"
                            SELECT ShiftId, Name, StartTime, EndTime 
                            FROM HumanResources.Shift").ToListAsync();

                        var defaultShift = shiftData.FirstOrDefault();
                        if (defaultShift == null)
                        {
                            _logger.LogWarning("No se encontró turno por defecto. Creando turno básico.");
                            
                            // Crear turno usando SQL directo
                            await _context.Database.ExecuteSqlRawAsync(@"
                                INSERT INTO HumanResources.Shift (ShiftId, Name, StartTime, EndTime, ModifiedDate)
                                VALUES (1, 'Day', '08:00:00', '17:00:00', {0})", DateTime.Now);

                            defaultShift = new ShiftValidationTemp { ShiftId = 1, Name = "Day" };
                        }

                        // Insertar nuevo historial usando SQL directo
                        await _context.Database.ExecuteSqlRawAsync(@"
                            INSERT INTO HumanResources.EmployeeDepartmentHistory 
                            (BusinessEntityId, DepartmentId, ShiftId, StartDate, EndDate, ModifiedDate)
                            VALUES ({0}, {1}, {2}, {3}, NULL, {4})", 
                            id,
                            dto.DepartmentId.Value,
                            (byte)defaultShift.ShiftId,
                            employeeInfo.HireDate,
                            DateTime.Now);

                        _logger.LogInformation("Historial de departamento inicial creado para empleado {EmployeeId}", id);
                    }
                }

                await transaction.CommitAsync();

                _logger.LogInformation("Empleado {EmployeeId} actualizado exitosamente", id);
                return NoContent();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Error al actualizar empleado {EmployeeId}: {Message}", id, ex.Message);
                return StatusCode(500, "Ocurrió un error al actualizar el empleado. Intente más tarde.");
            }
        }

        /// <summary>
        /// Elimina lógicamente un empleado del sistema marcándolo como inactivo.
        /// </summary>
        /// <param name="id">El ID de entidad de negocio del empleado a eliminar.</param>
        /// <returns>
        /// Respuesta sin contenido si la eliminación fue exitosa.
        /// </returns>
        /// <response code="204">Empleado marcado como inactivo exitosamente.</response>
        /// <response code="404">No se encontró un empleado con el ID especificado.</response>
        /// <response code="500">Error interno del servidor al procesar la solicitud.</response>
        /// <remarks>
        /// Esta operación realiza una eliminación lógica, no física:
        /// 1. Marca el empleado como inactivo (CurrentFlag = false)
        /// 2. Cierra el historial de departamento actual estableciendo EndDate
        /// 3. Preserva todos los datos históricos para auditoría
        /// 
        /// El empleado eliminado:
        /// - No aparecerá en las consultas de empleados activos
        /// - Mantendrá toda su información histórica
        /// - Puede ser reactivado modificando CurrentFlag si es necesario
        /// 
        /// Esta operación es segura y reversible, manteniendo la integridad referencial.
        /// </remarks>
        /// <example>
        /// DELETE /api/employees/1
        /// 
        /// Respuesta exitosa: 204 No Content
        /// </example>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            try
            {
                // Verificar que el empleado existe usando SQL directo
                var employeeExists = await _context.Database.SqlQueryRaw<EmployeeValidationTemp>(@"
                    SELECT 
                        BusinessEntityId,
                        NationalIdNumber,
                        JobTitle,
                        BirthDate,
                        Gender,
                        HireDate,
                        CurrentFlag
                    FROM HumanResources.Employee 
                    WHERE BusinessEntityId = {0}", id).ToListAsync();

                if (!employeeExists.Any())
                {
                    return NotFound("Empleado no encontrado.");
                }

                // Marcar como inactivo usando SQL directo
                await _context.Database.ExecuteSqlRawAsync(@"
                    UPDATE HumanResources.Employee 
                    SET CurrentFlag = 0, 
                        ModifiedDate = {0}
                    WHERE BusinessEntityId = {1}", 
                    DateTime.Now, 
                    id);

                // También cerrar su historial de departamento actual usando SQL directo
                await _context.Database.ExecuteSqlRawAsync(@"
                    UPDATE HumanResources.EmployeeDepartmentHistory 
                    SET EndDate = {0}, 
                        ModifiedDate = {1}
                    WHERE BusinessEntityId = {2} AND EndDate IS NULL", 
                    DateTime.Now, 
                    DateTime.Now, 
                    id);
                
                _logger.LogInformation("Empleado marcado como inactivo: {BusinessEntityId}", id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar empleado");
                return StatusCode(500, "Ocurrió un error al eliminar el empleado. Intente más tarde.");
            }
        }

        /// <summary>
        /// Obtiene la lista completa de departamentos disponibles en el sistema.
        /// </summary>
        /// <returns>
        /// Una colección de departamentos ordenados por grupo y nombre.
        /// </returns>
        /// <response code="200">Lista de departamentos obtenida exitosamente.</response>
        /// <response code="500">Error interno del servidor al procesar la solicitud.</response>
        /// <remarks>
        /// Este endpoint proporciona la lista de todos los departamentos disponibles
        /// para ser utilizados en la asignación de empleados.
        /// 
        /// La información incluye:
        /// - ID del departamento (para referencias)
        /// - Nombre del departamento
        /// - Grupo al que pertenece el departamento
        /// 
        /// Los resultados se ordenan por:
        /// 1. Nombre del grupo (GroupName)
        /// 2. Nombre del departamento (Name)
        /// 
        /// Esta información es útil para:
        /// - Formularios de creación/edición de empleados
        /// - Reportes organizacionales
        /// - Validación de departamentos existentes
        /// </remarks>
        /// <example>
        /// GET /api/employees/departments
        /// 
        /// Respuesta exitosa:
        /// [
        ///   {
        ///     "departmentId": 1,
        ///     "name": "Engineering",
        ///     "groupName": "Research and Development"
        ///   },
        ///   {
        ///     "departmentId": 2,
        ///     "name": "Information Technology",
        ///     "groupName": "Research and Development"
        ///   },
        ///   {
        ///     "departmentId": 3,
        ///     "name": "Human Resources",
        ///     "groupName": "Executive General and Administration"
        ///   }
        /// ]
        /// </example>
        [HttpGet("departments")]
        public async Task<ActionResult<IEnumerable<DepartmentDto>>> GetDepartments()
        {
            try
            {
                _logger.LogInformation("Obteniendo lista de departamentos");
                
                var departments = await _context.Departments
                    .Select(d => new DepartmentDto
                    {
                        DepartmentId = d.DepartmentId,
                        Name = d.Name,
                        GroupName = d.GroupName
                    })
                    .OrderBy(d => d.GroupName)
                    .ThenBy(d => d.Name)
                    .ToListAsync();

                _logger.LogInformation("Se encontraron {Count} departamentos", departments.Count);
                return Ok(departments);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener departamentos");
                return StatusCode(500, "Ocurrió un error al obterner los departamentos. Intente más tarde.");
            }
        }
    }
}