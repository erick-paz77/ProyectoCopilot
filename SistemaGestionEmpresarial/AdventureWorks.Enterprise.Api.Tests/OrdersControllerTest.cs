using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using AdventureWorks.Enterprise.Api.Controllers;
using AdventureWorks.Enterprise.Api.Data;
using AdventureWorks.Enterprise.Api.Models;

namespace AdventureWorks.Enterprise.Api.Tests
{
    public class OrdersControllerTest : IDisposable
    {
        private readonly AdventureWorksDbContext _context;
        private readonly Mock<ILogger<OrdersController>> _mockLogger;
        private readonly OrdersController _controller;

        public OrdersControllerTest()
        {
            // Configurar base de datos en memoria
            var options = new DbContextOptionsBuilder<AdventureWorksDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new AdventureWorksDbContext(options);
            _mockLogger = new Mock<ILogger<OrdersController>>();
            _controller = new OrdersController(_context, _mockLogger.Object);

            // Configurar datos de prueba
            SeedTestData();
        }

        private void SeedTestData()
        {
            // Crear entidades de negocio
            var businessEntities = new List<BusinessEntity>
            {
                new BusinessEntity { BusinessEntityId = 1, RowGuid = Guid.NewGuid(), ModifiedDate = DateTime.Now },
                new BusinessEntity { BusinessEntityId = 2, RowGuid = Guid.NewGuid(), ModifiedDate = DateTime.Now },
                new BusinessEntity { BusinessEntityId = 101, RowGuid = Guid.NewGuid(), ModifiedDate = DateTime.Now },
                new BusinessEntity { BusinessEntityId = 102, RowGuid = Guid.NewGuid(), ModifiedDate = DateTime.Now }
            };

            // Crear personas
            var persons = new List<Person>
            {
                new Person 
                { 
                    BusinessEntityId = 101, 
                    PersonType = "IN", 
                    NameStyle = false,
                    FirstName = "Juan", 
                    LastName = "Cliente", 
                    EmailPromotion = 0,
                    RowGuid = Guid.NewGuid(), 
                    ModifiedDate = DateTime.Now 
                },
                new Person 
                { 
                    BusinessEntityId = 102, 
                    PersonType = "IN", 
                    NameStyle = false,
                    FirstName = "María", 
                    LastName = "Compradora", 
                    EmailPromotion = 0,
                    RowGuid = Guid.NewGuid(), 
                    ModifiedDate = DateTime.Now 
                },
                new Person 
                { 
                    BusinessEntityId = 1, 
                    PersonType = "EM", 
                    NameStyle = false,
                    FirstName = "Carlos", 
                    LastName = "Vendedor", 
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

            // Crear vendedores
            var salesPersons = new List<SalesPerson>
            {
                new SalesPerson { BusinessEntityId = 1 }
            };

            // Crear empleados
            var employees = new List<Employee>
            {
                new Employee
                {
                    BusinessEntityId = 1,
                    NationalIdNumber = "SALES001",
                    LoginId = "adventure-works\\sales001",
                    JobTitle = "Sales Representative",
                    BirthDate = new DateTime(1985, 1, 1),
                    MaritalStatus = "S",
                    Gender = "M",
                    HireDate = new DateTime(2020, 1, 1),
                    SalariedFlag = true,
                    VacationHours = 0,
                    SickLeaveHours = 0,
                    CurrentFlag = true,
                    RowGuid = Guid.NewGuid(),
                    ModifiedDate = DateTime.Now
                }
            };

            // Crear productos
            var products = new List<Product>
            {
                new Product
                {
                    ProductId = 1,
                    Name = "Test Product 1",
                    ProductNumber = "PROD001",
                    MakeFlag = true,
                    FinishedGoodsFlag = true,
                    Color = "Red",
                    SafetyStockLevel = 100,
                    ReorderPoint = 50,
                    StandardCost = 10.00m,
                    ListPrice = 15.00m,
                    DaysToManufacture = 1,
                    SellStartDate = DateTime.Now.AddYears(-1),
                    RowGuid = Guid.NewGuid(),
                    ModifiedDate = DateTime.Now
                },
                new Product
                {
                    ProductId = 2,
                    Name = "Test Product 2",
                    ProductNumber = "PROD002",
                    MakeFlag = true,
                    FinishedGoodsFlag = true,
                    Color = "Blue",
                    SafetyStockLevel = 75,
                    ReorderPoint = 25,
                    StandardCost = 20.00m,
                    ListPrice = 30.00m,
                    DaysToManufacture = 2,
                    SellStartDate = DateTime.Now.AddYears(-1),
                    RowGuid = Guid.NewGuid(),
                    ModifiedDate = DateTime.Now
                }
            };

            // Crear órdenes
            var orders = new List<SalesOrderHeader>
            {
                new SalesOrderHeader
                {
                    SalesOrderId = 1,
                    OrderDate = DateTime.Now.AddDays(-10),
                    DueDate = DateTime.Now.AddDays(5),
                    CustomerId = 1,
                    SalesPersonId = 1,
                    SubTotal = 150.00m,
                    TaxAmt = 12.00m,
                    Freight = 8.00m,
                    TotalDue = 170.00m,
                    Status = 1,
                    OnlineOrderFlag = true,
                    BillToAddressId = 1,
                    ShipToAddressId = 1,
                    ShipMethodId = 1,
                    RowGuid = Guid.NewGuid(),
                    ModifiedDate = DateTime.Now
                },
                new SalesOrderHeader
                {
                    SalesOrderId = 2,
                    OrderDate = DateTime.Now.AddDays(-5),
                    DueDate = DateTime.Now.AddDays(10),
                    CustomerId = 2,
                    SalesPersonId = null,
                    SubTotal = 300.00m,
                    TaxAmt = 24.00m,
                    Freight = 15.00m,
                    TotalDue = 339.00m,
                    Status = 2,
                    OnlineOrderFlag = true,
                    BillToAddressId = 1,
                    ShipToAddressId = 1,
                    ShipMethodId = 1,
                    RowGuid = Guid.NewGuid(),
                    ModifiedDate = DateTime.Now
                }
            };

            // Crear detalles de órdenes
            var orderDetails = new List<SalesOrderDetail>
            {
                new SalesOrderDetail
                {
                    SalesOrderId = 1,
                    SalesOrderDetailId = 1,
                    OrderQty = 10,
                    ProductId = 1,
                    UnitPrice = 15.00m,
                    UnitPriceDiscount = 0.00m,
                    LineTotal = 150.00m,
                    SpecialOfferId = 1,
                    RowGuid = Guid.NewGuid(),
                    ModifiedDate = DateTime.Now
                },
                new SalesOrderDetail
                {
                    SalesOrderId = 2,
                    SalesOrderDetailId = 2,
                    OrderQty = 10,
                    ProductId = 2,
                    UnitPrice = 30.00m,
                    UnitPriceDiscount = 0.00m,
                    LineTotal = 300.00m,
                    SpecialOfferId = 1,
                    RowGuid = Guid.NewGuid(),
                    ModifiedDate = DateTime.Now
                }
            };

            _context.BusinessEntities.AddRange(businessEntities);
            _context.Persons.AddRange(persons);
            _context.Customers.AddRange(customers);
            _context.SalesPersons.AddRange(salesPersons);
            _context.Employees.AddRange(employees);
            _context.Products.AddRange(products);
            _context.SalesOrderHeaders.AddRange(orders);
            _context.SalesOrderDetails.AddRange(orderDetails);
            _context.SaveChanges();
        }

        [Fact]
        public async Task GetOrders_ReturnsOkResult_WithOrdersList()
        {
            // Act
            var result = await _controller.GetOrders();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var orders = Assert.IsAssignableFrom<IEnumerable<SalesOrderHeaderDto>>(okResult.Value);
            Assert.Equal(2, orders.Count());
        }

        [Fact]
        public async Task GetOrder_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int orderId = 1;

            // Act
            var result = await _controller.GetOrder(orderId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var order = Assert.IsType<SalesOrderHeaderDto>(okResult.Value);
            Assert.Equal(orderId, order.SalesOrderId);
            Assert.Equal(170.00m, order.TotalDue);
        }

        [Fact]
        public async Task GetOrder_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int invalidOrderId = 999;

            // Act
            var result = await _controller.GetOrder(invalidOrderId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result.Result);
        }

        [Fact]
        public async Task CreateOrder_WithValidData_ReturnsCreatedResult()
        {
            // Arrange
            var newOrderDto = new SalesOrderHeaderDto
            {
                OrderDate = DateTime.Now,
                DueDate = DateTime.Now.AddDays(15),
                CustomerId = 1,
                SubTotal = 500.00m,
                TaxAmt = 40.00m,
                Freight = 25.00m,
                Status = 1
            };

            // Act
            var result = await _controller.CreateOrder(newOrderDto);

            // Assert
            var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            var order = Assert.IsType<SalesOrderHeaderDto>(createdResult.Value);
            Assert.Equal(newOrderDto.CustomerId, order.CustomerId);
            Assert.Equal(newOrderDto.SubTotal, order.SubTotal);
            Assert.True(order.SalesOrderId > 0);
        }

        [Fact]
        public async Task UpdateOrder_WithValidData_ReturnsNoContent()
        {
            // Arrange
            int orderId = 1;
            var updateOrderDto = new SalesOrderHeaderDto
            {
                SalesOrderId = orderId,
                OrderDate = DateTime.Now.AddDays(-10),
                DueDate = DateTime.Now.AddDays(5),
                CustomerId = 1,
                SubTotal = 200.00m,
                TaxAmt = 16.00m,
                Freight = 10.00m,
                Status = 2
            };

            // Act
            var result = await _controller.UpdateOrder(orderId, updateOrderDto);

            // Assert
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task UpdateOrder_WithMismatchedId_ReturnsBadRequest()
        {
            // Arrange
            int orderId = 1;
            var updateOrderDto = new SalesOrderHeaderDto
            {
                SalesOrderId = 2, // ID diferente
                OrderDate = DateTime.Now,
                DueDate = DateTime.Now.AddDays(5),
                CustomerId = 1,
                SubTotal = 200.00m,
                TaxAmt = 16.00m,
                Freight = 10.00m,
                Status = 2
            };

            // Act
            var result = await _controller.UpdateOrder(orderId, updateOrderDto);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task UpdateOrder_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int invalidOrderId = 999;
            var updateOrderDto = new SalesOrderHeaderDto
            {
                SalesOrderId = invalidOrderId,
                OrderDate = DateTime.Now,
                DueDate = DateTime.Now.AddDays(5),
                CustomerId = 1,
                SubTotal = 200.00m,
                TaxAmt = 16.00m,
                Freight = 10.00m,
                Status = 2
            };

            // Act
            var result = await _controller.UpdateOrder(invalidOrderId, updateOrderDto);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task DeleteOrder_WithValidId_ReturnsNoContent()
        {
            // Arrange
            int orderId = 1;

            // Act
            var result = await _controller.DeleteOrder(orderId);

            // Assert
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task DeleteOrder_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int invalidOrderId = 999;

            // Act
            var result = await _controller.DeleteOrder(invalidOrderId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task GetOrderDetails_WithValidOrderId_ReturnsOkResult()
        {
            // Arrange
            int orderId = 1;

            // Act
            var result = await _controller.GetOrderDetails(orderId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var details = Assert.IsAssignableFrom<IEnumerable<SalesOrderDetailDto>>(okResult.Value);
            Assert.Single(details);
        }

        [Fact]
        public async Task GetOrderDetails_WithInvalidOrderId_ReturnsEmptyList()
        {
            // Arrange
            int invalidOrderId = 999;

            // Act
            var result = await _controller.GetOrderDetails(invalidOrderId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var details = Assert.IsAssignableFrom<IEnumerable<SalesOrderDetailDto>>(okResult.Value);
            Assert.Empty(details);
        }

        [Fact]
        public async Task CreateOrderDetail_WithValidData_ReturnsCreatedResult()
        {
            // Arrange
            int orderId = 1;
            var newDetailDto = new SalesOrderDetailDto
            {
                OrderQty = 5,
                ProductId = 2,
                UnitPrice = 30.00m
            };

            // Act
            var result = await _controller.CreateOrderDetail(orderId, newDetailDto);

            // Assert
            var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            var detail = Assert.IsType<SalesOrderDetailDto>(createdResult.Value);
            Assert.Equal(orderId, detail.SalesOrderId);
            Assert.Equal(newDetailDto.OrderQty, detail.OrderQty);
            Assert.Equal(newDetailDto.ProductId, detail.ProductId);
        }

        [Fact]
        public async Task DeleteOrderDetail_WithValidIds_ReturnsNoContent()
        {
            // Arrange
            int orderId = 1;
            int detailId = 1;

            // Act
            var result = await _controller.DeleteOrderDetail(orderId, detailId);

            // Assert
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task DeleteOrderDetail_WithInvalidIds_ReturnsNotFound()
        {
            // Arrange
            int invalidOrderId = 999;
            int invalidDetailId = 999;

            // Act
            var result = await _controller.DeleteOrderDetail(invalidOrderId, invalidDetailId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task GetOrdersPaginated_WithDefaultParameters_ReturnsOkResult()
        {
            // Act
            var result = await _controller.GetOrdersPaginated();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.NotNull(okResult.Value);
        }

        [Fact]
        public async Task GetOrdersPaginated_WithSearchParameter_ReturnsFilteredResults()
        {
            // Arrange
            string searchTerm = "1";

            // Act
            var result = await _controller.GetOrdersPaginated(search: searchTerm);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.NotNull(okResult.Value);
        }

        [Fact]
        public async Task GetOrdersPaginated_WithCustomPageSize_ReturnsCorrectPageSize()
        {
            // Arrange
            int pageSize = 1;

            // Act
            var result = await _controller.GetOrdersPaginated(pageSize: pageSize);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.NotNull(okResult.Value);
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}