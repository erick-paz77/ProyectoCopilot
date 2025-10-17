using Microsoft.EntityFrameworkCore;
using AdventureWorks.Enterprise.Api.Data;
using AdventureWorks.Enterprise.Api.Models;

namespace AdventureWorks.Enterprise.Api.Tests.Helpers
{
    /// <summary>
    /// Clase auxiliar para crear contextos de base de datos en memoria para pruebas
    /// </summary>
    public static class TestDbContextFactory
    {
        /// <summary>
        /// Crea un contexto de base de datos en memoria para pruebas
        /// </summary>
        /// <param name="databaseName">Nombre único para la base de datos en memoria</param>
        /// <returns>Contexto de base de datos configurado para pruebas</returns>
        public static AdventureWorksDbContext CreateInMemoryContext(string? databaseName = null)
        {
            var options = new DbContextOptionsBuilder<AdventureWorksDbContext>()
                .UseInMemoryDatabase(databaseName: databaseName ?? Guid.NewGuid().ToString())
                .Options;

            return new AdventureWorksDbContext(options);
        }

        /// <summary>
        /// Crea datos de prueba básicos para empleados
        /// </summary>
        /// <param name="context">Contexto de base de datos</param>
        public static void SeedBasicEmployeeData(AdventureWorksDbContext context)
        {
            // Crear departamentos
            var departments = new List<Department>
            {
                new Department { DepartmentId = 1, Name = "IT", GroupName = "Technology", ModifiedDate = DateTime.Now },
                new Department { DepartmentId = 2, Name = "HR", GroupName = "Administration", ModifiedDate = DateTime.Now },
                new Department { DepartmentId = 3, Name = "Sales", GroupName = "Sales & Marketing", ModifiedDate = DateTime.Now }
            };

            // Crear turnos
            var shifts = new List<Shift>
            {
                new Shift { ShiftId = 1, Name = "Day", StartTime = new TimeSpan(8, 0, 0), EndTime = new TimeSpan(17, 0, 0), ModifiedDate = DateTime.Now },
                new Shift { ShiftId = 2, Name = "Evening", StartTime = new TimeSpan(16, 0, 0), EndTime = new TimeSpan(24, 0, 0), ModifiedDate = DateTime.Now }
            };

            context.Departments.AddRange(departments);
            context.Shifts.AddRange(shifts);
            context.SaveChanges();
        }

        /// <summary>
        /// Crea datos de prueba básicos para productos
        /// </summary>
        /// <param name="context">Contexto de base de datos</param>
        public static void SeedBasicProductData(AdventureWorksDbContext context)
        {
            // Crear subcategorías de productos
            var subcategories = new List<ProductSubcategory>
            {
                new ProductSubcategory 
                { 
                    ProductSubcategoryId = 1, 
                    Name = "Electronics", 
                    ProductCategoryId = 1,
                    RowGuid = Guid.NewGuid(), 
                    ModifiedDate = DateTime.Now 
                },
                new ProductSubcategory 
                { 
                    ProductSubcategoryId = 2, 
                    Name = "Accessories", 
                    ProductCategoryId = 1,
                    RowGuid = Guid.NewGuid(), 
                    ModifiedDate = DateTime.Now 
                }
            };

            // Crear ubicaciones
            var locations = new List<Location>
            {
                new Location
                {
                    LocationId = 1,
                    Name = "Main Warehouse",
                    CostRate = 15.00m,
                    Availability = 96.00m,
                    ModifiedDate = DateTime.Now
                },
                new Location
                {
                    LocationId = 2,
                    Name = "Secondary Warehouse",
                    CostRate = 12.00m,
                    Availability = 108.00m,
                    ModifiedDate = DateTime.Now
                }
            };

            context.ProductSubcategories.AddRange(subcategories);
            context.Locations.AddRange(locations);
            context.SaveChanges();
        }

        /// <summary>
        /// Crea datos de prueba básicos para órdenes
        /// </summary>
        /// <param name="context">Contexto de base de datos</param>
        public static void SeedBasicOrderData(AdventureWorksDbContext context)
        {
            // Crear entidades de negocio
            var businessEntities = new List<BusinessEntity>
            {
                new BusinessEntity { BusinessEntityId = 101, RowGuid = Guid.NewGuid(), ModifiedDate = DateTime.Now },
                new BusinessEntity { BusinessEntityId = 102, RowGuid = Guid.NewGuid(), ModifiedDate = DateTime.Now },
                new BusinessEntity { BusinessEntityId = 201, RowGuid = Guid.NewGuid(), ModifiedDate = DateTime.Now }
            };

            // Crear personas
            var persons = new List<Person>
            {
                new Person 
                { 
                    BusinessEntityId = 101, 
                    PersonType = "IN", 
                    NameStyle = false,
                    FirstName = "John", 
                    LastName = "Customer", 
                    EmailPromotion = 0,
                    RowGuid = Guid.NewGuid(), 
                    ModifiedDate = DateTime.Now 
                },
                new Person 
                { 
                    BusinessEntityId = 102, 
                    PersonType = "IN", 
                    NameStyle = false,
                    FirstName = "Jane", 
                    LastName = "Buyer", 
                    EmailPromotion = 0,
                    RowGuid = Guid.NewGuid(), 
                    ModifiedDate = DateTime.Now 
                },
                new Person 
                { 
                    BusinessEntityId = 201, 
                    PersonType = "EM", 
                    NameStyle = false,
                    FirstName = "Sales", 
                    LastName = "Person", 
                    EmailPromotion = 0,
                    RowGuid = Guid.NewGuid(), 
                    ModifiedDate = DateTime.Now 
                }
            };

            // Crear clientes
            var customers = new List<Customer>
            {
                new Customer 
                { 
                    CustomerId = 1, 
                    PersonId = 101, 
                    AccountNumber = "CUST001",
                    RowGuid = Guid.NewGuid(), 
                    ModifiedDate = DateTime.Now 
                },
                new Customer 
                { 
                    CustomerId = 2, 
                    PersonId = 102, 
                    AccountNumber = "CUST002",
                    RowGuid = Guid.NewGuid(), 
                    ModifiedDate = DateTime.Now 
                }
            };

            context.BusinessEntities.AddRange(businessEntities);
            context.Persons.AddRange(persons);
            context.Customers.AddRange(customers);
            context.SaveChanges();
        }
    }

    /// <summary>
    /// Clase auxiliar con datos de prueba estáticos
    /// </summary>
    public static class TestData
    {
        public static readonly DateTime TestDate = new DateTime(2024, 1, 1);
        public static readonly DateTime TestDateFuture = new DateTime(2024, 12, 31);

        public static EmployeeDto CreateValidEmployeeDto(string suffix = "")
        {
            return new EmployeeDto
            {
                FullName = $"Test Employee{suffix}",
                NationalIdNumber = $"TEST{suffix.PadLeft(4, '0')}",
                JobTitle = $"Test Position{suffix}",
                BirthDate = new DateTime(1990, 1, 1),
                Gender = "M",
                HireDate = TestDate,
                CurrentFlag = true,
                DepartmentId = 1
            };
        }

        public static ProductDto CreateValidProductDto(string suffix = "")
        {
            return new ProductDto
            {
                Name = $"Test Product{suffix}",
                ProductNumber = $"PROD{suffix.PadLeft(3, '0')}",
                ListPrice = 100.00m,
                StandardCost = 60.00m,
                DaysToManufacture = 5,
                ProductSubcategoryId = 1,
                SellStartDate = TestDate
            };
        }

        public static SalesOrderHeaderDto CreateValidOrderDto(string suffix = "")
        {
            return new SalesOrderHeaderDto
            {
                OrderDate = TestDate,
                DueDate = TestDateFuture,
                CustomerId = 1,
                SubTotal = 1000.00m,
                TaxAmt = 80.00m,
                Freight = 20.00m,
                Status = 1
            };
        }

        public static ProductInventoryDto CreateValidInventoryDto(int productId = 1, short locationId = 1)
        {
            return new ProductInventoryDto
            {
                ProductId = productId,
                LocationId = locationId,
                Shelf = "A-1-1",
                Bin = 1,
                Quantity = 100
            };
        }
    }
}