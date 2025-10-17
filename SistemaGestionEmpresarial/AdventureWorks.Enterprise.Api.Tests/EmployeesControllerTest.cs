using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using AdventureWorks.Enterprise.Api.Controllers;
using AdventureWorks.Enterprise.Api.Data;
using AdventureWorks.Enterprise.Api.Models;

namespace AdventureWorks.Enterprise.Api.Tests
{
    public class EmployeesControllerTest : IDisposable
    {
        private readonly AdventureWorksDbContext _context;
        private readonly Mock<ILogger<EmployeesController>> _mockLogger;
        private readonly EmployeesController _controller;

        public EmployeesControllerTest()
        {
            // Configurar base de datos en memoria
            var options = new DbContextOptionsBuilder<AdventureWorksDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new AdventureWorksDbContext(options);
            _mockLogger = new Mock<ILogger<EmployeesController>>();
            _controller = new EmployeesController(_context, _mockLogger.Object);

            // Configurar datos de prueba
            SeedTestData();
        }

        private void SeedTestData()
        {
            // Crear departamentos de prueba
            var departments = new List<Department>
            {
                new Department { DepartmentId = 1, Name = "IT", GroupName = "Technology", ModifiedDate = DateTime.Now },
                new Department { DepartmentId = 2, Name = "HR", GroupName = "Administration", ModifiedDate = DateTime.Now }
            };

            // Crear turnos de prueba
            var shifts = new List<Shift>
            {
                new Shift { ShiftId = 1, Name = "Day", StartTime = new TimeSpan(8, 0, 0), EndTime = new TimeSpan(17, 0, 0), ModifiedDate = DateTime.Now }
            };

            // Crear entidades de negocio de prueba
            var businessEntities = new List<BusinessEntity>
            {
                new BusinessEntity { BusinessEntityId = 1, RowGuid = Guid.NewGuid(), ModifiedDate = DateTime.Now },
                new BusinessEntity { BusinessEntityId = 2, RowGuid = Guid.NewGuid(), ModifiedDate = DateTime.Now }
            };

            // Crear personas de prueba
            var persons = new List<Person>
            {
                new Person 
                { 
                    BusinessEntityId = 1, 
                    PersonType = "EM", 
                    NameStyle = false,
                    FirstName = "Juan", 
                    LastName = "Pérez", 
                    EmailPromotion = 0,
                    RowGuid = Guid.NewGuid(), 
                    ModifiedDate = DateTime.Now 
                },
                new Person 
                { 
                    BusinessEntityId = 2, 
                    PersonType = "EM", 
                    NameStyle = false,
                    FirstName = "María", 
                    LastName = "González", 
                    EmailPromotion = 0,
                    RowGuid = Guid.NewGuid(), 
                    ModifiedDate = DateTime.Now 
                }
            };

            // Crear empleados de prueba
            var employees = new List<Employee>
            {
                new Employee
                {
                    BusinessEntityId = 1,
                    NationalIdNumber = "12345678",
                    LoginId = "adventure-works\\12345678",
                    JobTitle = "Developer",
                    BirthDate = new DateTime(1990, 1, 1),
                    MaritalStatus = "S",
                    Gender = "M",
                    HireDate = new DateTime(2020, 1, 1),
                    SalariedFlag = true,
                    VacationHours = 0,
                    SickLeaveHours = 0,
                    CurrentFlag = true,
                    RowGuid = Guid.NewGuid(),
                    ModifiedDate = DateTime.Now
                },
                new Employee
                {
                    BusinessEntityId = 2,
                    NationalIdNumber = "87654321",
                    LoginId = "adventure-works\\87654321",
                    JobTitle = "Analyst",
                    BirthDate = new DateTime(1985, 5, 15),
                    MaritalStatus = "M",
                    Gender = "F",
                    HireDate = new DateTime(2019, 3, 15),
                    SalariedFlag = true,
                    VacationHours = 0,
                    SickLeaveHours = 0,
                    CurrentFlag = true,
                    RowGuid = Guid.NewGuid(),
                    ModifiedDate = DateTime.Now
                }
            };

            // Crear historial de departamentos
            var employeeDepartmentHistories = new List<EmployeeDepartmentHistory>
            {
                new EmployeeDepartmentHistory
                {
                    BusinessEntityId = 1,
                    DepartmentId = 1,
                    ShiftId = 1,
                    StartDate = new DateTime(2020, 1, 1),
                    EndDate = null,
                    ModifiedDate = DateTime.Now
                },
                new EmployeeDepartmentHistory
                {
                    BusinessEntityId = 2,
                    DepartmentId = 2,
                    ShiftId = 1,
                    StartDate = new DateTime(2019, 3, 15),
                    EndDate = null,
                    ModifiedDate = DateTime.Now
                }
            };

            _context.Departments.AddRange(departments);
            _context.Shifts.AddRange(shifts);
            _context.BusinessEntities.AddRange(businessEntities);
            _context.Persons.AddRange(persons);
            _context.Employees.AddRange(employees);
            _context.EmployeeDepartmentHistories.AddRange(employeeDepartmentHistories);
            _context.SaveChanges();
        }

        [Fact]
        public async Task GetEmployees_ReturnsOkResult_WithEmployeesList()
        {
            // Act
            var result = await _controller.GetEmployees();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var employees = Assert.IsAssignableFrom<IEnumerable<EmployeeDto>>(okResult.Value);
            Assert.Equal(2, employees.Count());
        }

        [Fact]
        public async Task GetEmployee_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int employeeId = 1;

            // Act
            var result = await _controller.GetEmployee(employeeId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var employee = Assert.IsType<EmployeeDto>(okResult.Value);
            Assert.Equal(employeeId, employee.BusinessEntityId);
            Assert.Equal("Juan Pérez", employee.FullName.Trim());
        }

        [Fact]
        public async Task GetEmployee_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int invalidEmployeeId = 999;

            // Act
            var result = await _controller.GetEmployee(invalidEmployeeId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result.Result);
        }

        [Fact]
        public async Task CreateEmployee_WithValidData_ReturnsCreatedResult()
        {
            // Arrange
            var newEmployeeDto = new EmployeeDto
            {
                FullName = "Carlos Rodríguez",
                NationalIdNumber = "11223344",
                JobTitle = "Manager",
                BirthDate = new DateTime(1980, 8, 20),
                Gender = "M",
                HireDate = DateTime.Now,
                CurrentFlag = true,
                DepartmentId = 1
            };

            // Act
            var result = await _controller.CreateEmployee(newEmployeeDto);

            // Assert
            var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            var employee = Assert.IsType<EmployeeDto>(createdResult.Value);
            Assert.Equal(newEmployeeDto.FullName, employee.FullName);
            Assert.Equal(newEmployeeDto.NationalIdNumber, employee.NationalIdNumber);
            Assert.True(employee.BusinessEntityId > 0);
        }

        [Fact]
        public async Task CreateEmployee_WithDuplicateNationalId_ReturnsConflict()
        {
            // Arrange
            var duplicateEmployeeDto = new EmployeeDto
            {
                FullName = "Test Duplicate",
                NationalIdNumber = "12345678", // Ya existe
                JobTitle = "Tester",
                BirthDate = new DateTime(1990, 1, 1),
                Gender = "M",
                HireDate = DateTime.Now,
                CurrentFlag = true,
                DepartmentId = 1
            };

            // Act
            var result = await _controller.CreateEmployee(duplicateEmployeeDto);

            // Assert
            Assert.IsType<ConflictObjectResult>(result.Result);
        }

        [Fact]
        public async Task CreateEmployee_WithInvalidData_ReturnsBadRequest()
        {
            // Arrange
            var invalidEmployeeDto = new EmployeeDto
            {
                FullName = "", // Vacío
                NationalIdNumber = "",
                JobTitle = "",
                BirthDate = new DateTime(1990, 1, 1),
                Gender = "M",
                HireDate = DateTime.Now,
                CurrentFlag = true,
                DepartmentId = null // Requerido
            };

            // Act
            var result = await _controller.CreateEmployee(invalidEmployeeDto);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result.Result);
        }

        [Fact]
        public async Task UpdateEmployee_WithValidData_ReturnsNoContent()
        {
            // Arrange
            int employeeId = 1;
            var updateEmployeeDto = new EmployeeDto
            {
                BusinessEntityId = employeeId,
                FullName = "Juan Carlos Pérez",
                NationalIdNumber = "12345678",
                JobTitle = "Senior Developer",
                BirthDate = new DateTime(1990, 1, 1),
                Gender = "M",
                HireDate = new DateTime(2020, 1, 1),
                CurrentFlag = true,
                DepartmentId = 1
            };

            // Act
            var result = await _controller.UpdateEmployee(employeeId, updateEmployeeDto);

            // Assert
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task UpdateEmployee_WithMismatchedId_ReturnsBadRequest()
        {
            // Arrange
            int employeeId = 1;
            var updateEmployeeDto = new EmployeeDto
            {
                BusinessEntityId = 2, // ID diferente
                FullName = "Juan Carlos Pérez",
                NationalIdNumber = "12345678",
                JobTitle = "Senior Developer",
                BirthDate = new DateTime(1990, 1, 1),
                Gender = "M",
                HireDate = new DateTime(2020, 1, 1),
                CurrentFlag = true,
                DepartmentId = 1
            };

            // Act
            var result = await _controller.UpdateEmployee(employeeId, updateEmployeeDto);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task UpdateEmployee_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int invalidEmployeeId = 999;
            var updateEmployeeDto = new EmployeeDto
            {
                BusinessEntityId = invalidEmployeeId,
                FullName = "Test Employee",
                NationalIdNumber = "99999999",
                JobTitle = "Tester",
                BirthDate = new DateTime(1990, 1, 1),
                Gender = "M",
                HireDate = new DateTime(2020, 1, 1),
                CurrentFlag = true,
                DepartmentId = 1
            };

            // Act
            var result = await _controller.UpdateEmployee(invalidEmployeeId, updateEmployeeDto);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task DeleteEmployee_WithValidId_ReturnsNoContent()
        {
            // Arrange
            int employeeId = 1;

            // Act
            var result = await _controller.DeleteEmployee(employeeId);

            // Assert
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task DeleteEmployee_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int invalidEmployeeId = 999;

            // Act
            var result = await _controller.DeleteEmployee(invalidEmployeeId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task GetDepartments_ReturnsOkResult_WithDepartmentsList()
        {
            // Act
            var result = await _controller.GetDepartments();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var departments = Assert.IsAssignableFrom<IEnumerable<DepartmentDto>>(okResult.Value);
            Assert.Equal(2, departments.Count());
        }

        [Fact]
        public async Task CreateEmployee_WithNonExistentDepartment_ReturnsBadRequest()
        {
            // Arrange
            var newEmployeeDto = new EmployeeDto
            {
                FullName = "Test Employee",
                NationalIdNumber = "99887766",
                JobTitle = "Tester",
                BirthDate = new DateTime(1990, 1, 1),
                Gender = "M",
                HireDate = DateTime.Now,
                CurrentFlag = true,
                DepartmentId = 999 // Departamento que no existe
            };

            // Act
            var result = await _controller.CreateEmployee(newEmployeeDto);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result.Result);
        }

        [Fact]
        public async Task CreateEmployee_WithInvalidNameFormat_ReturnsBadRequest()
        {
            // Arrange
            var newEmployeeDto = new EmployeeDto
            {
                FullName = "OnlyOneName", // Solo un nombre, necesita al menos nombre y apellido
                NationalIdNumber = "55443322",
                JobTitle = "Tester",
                BirthDate = new DateTime(1990, 1, 1),
                Gender = "M",
                HireDate = DateTime.Now,
                CurrentFlag = true,
                DepartmentId = 1
            };

            // Act
            var result = await _controller.CreateEmployee(newEmployeeDto);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result.Result);
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}