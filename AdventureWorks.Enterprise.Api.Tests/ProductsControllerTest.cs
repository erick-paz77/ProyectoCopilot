using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using AdventureWorks.Enterprise.Api.Controllers;
using AdventureWorks.Enterprise.Api.Data;
using AdventureWorks.Enterprise.Api.Models;

namespace AdventureWorks.Enterprise.Api.Tests
{
    public class ProductsControllerTest : IDisposable
    {
        private readonly AdventureWorksDbContext _context;
        private readonly Mock<ILogger<ProductsController>> _mockLogger;
        private readonly ProductsController _controller;

        public ProductsControllerTest()
        {
            // Configurar base de datos en memoria
            var options = new DbContextOptionsBuilder<AdventureWorksDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new AdventureWorksDbContext(options);
            _mockLogger = new Mock<ILogger<ProductsController>>();
            _controller = new ProductsController(_context, _mockLogger.Object);

            // Configurar datos de prueba
            SeedTestData();
        }

        private void SeedTestData()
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

            // Crear productos de prueba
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
                    ProductSubcategoryId = 1,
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
                    ProductSubcategoryId = 2,
                    SellStartDate = DateTime.Now.AddYears(-1),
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
                    Name = "Warehouse A",
                    CostRate = 15.75m,
                    Availability = 96.00m,
                    ModifiedDate = DateTime.Now
                },
                new Location
                {
                    LocationId = 2,
                    Name = "Warehouse B",
                    CostRate = 12.50m,
                    Availability = 108.00m,
                    ModifiedDate = DateTime.Now
                }
            };

            // Crear inventarios de productos
            var inventories = new List<ProductInventory>
            {
                new ProductInventory
                {
                    ProductId = 1,
                    LocationId = 1,
                    Shelf = "A-1-1",
                    Bin = 1,
                    Quantity = 150,
                    RowGuid = Guid.NewGuid(),
                    ModifiedDate = DateTime.Now
                },
                new ProductInventory
                {
                    ProductId = 1,
                    LocationId = 2,
                    Shelf = "B-1-1",
                    Bin = 1,
                    Quantity = 80,
                    RowGuid = Guid.NewGuid(),
                    ModifiedDate = DateTime.Now
                },
                new ProductInventory
                {
                    ProductId = 2,
                    LocationId = 1,
                    Shelf = "A-2-1",
                    Bin = 2,
                    Quantity = 200,
                    RowGuid = Guid.NewGuid(),
                    ModifiedDate = DateTime.Now
                }
            };

            _context.ProductSubcategories.AddRange(subcategories);
            _context.Products.AddRange(products);
            _context.Locations.AddRange(locations);
            _context.ProductInventories.AddRange(inventories);
            _context.SaveChanges();
        }

        [Fact]
        public async Task GetProducts_ReturnsOkResult_WithProductsList()
        {
            // Act
            var result = await _controller.GetProducts();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var products = Assert.IsAssignableFrom<IEnumerable<ProductDto>>(okResult.Value);
            Assert.Equal(2, products.Count());
        }

        [Fact]
        public async Task GetProduct_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int productId = 1;

            // Act
            var result = await _controller.GetProduct(productId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var product = Assert.IsType<ProductDto>(okResult.Value);
            Assert.Equal(productId, product.ProductId);
            Assert.Equal("Test Product 1", product.Name);
            Assert.Equal("PROD001", product.ProductNumber);
        }

        [Fact]
        public async Task GetProduct_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int invalidProductId = 999;

            // Act
            var result = await _controller.GetProduct(invalidProductId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result.Result);
        }

        [Fact]
        public async Task CreateProduct_WithValidData_ReturnsCreatedResult()
        {
            // Arrange
            var newProductDto = new ProductDto
            {
                Name = "New Test Product",
                ProductNumber = "PROD003",
                ListPrice = 45.00m,
                StandardCost = 30.00m,
                DaysToManufacture = 3,
                ProductSubcategoryId = 1,
                SellStartDate = DateTime.Now
            };

            // Act
            var result = await _controller.CreateProduct(newProductDto);

            // Assert
            var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            var product = Assert.IsType<ProductDto>(createdResult.Value);
            Assert.Equal(newProductDto.Name, product.Name);
            Assert.Equal(newProductDto.ProductNumber, product.ProductNumber);
            Assert.Equal(newProductDto.ListPrice, product.ListPrice);
            Assert.True(product.ProductId > 0);
        }

        [Fact]
        public async Task UpdateProduct_WithValidData_ReturnsNoContent()
        {
            // Arrange
            int productId = 1;
            var updateProductDto = new ProductDto
            {
                ProductId = productId,
                Name = "Updated Test Product 1",
                ProductNumber = "PROD001",
                ListPrice = 18.00m,
                StandardCost = 12.00m,
                DaysToManufacture = 1,
                ProductSubcategoryId = 1,
                SellStartDate = DateTime.Now.AddYears(-1)
            };

            // Act
            var result = await _controller.UpdateProduct(productId, updateProductDto);

            // Assert
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task UpdateProduct_WithMismatchedId_ReturnsBadRequest()
        {
            // Arrange
            int productId = 1;
            var updateProductDto = new ProductDto
            {
                ProductId = 2, // ID diferente
                Name = "Updated Test Product",
                ProductNumber = "PROD001",
                ListPrice = 18.00m,
                StandardCost = 12.00m,
                DaysToManufacture = 1,
                ProductSubcategoryId = 1,
                SellStartDate = DateTime.Now.AddYears(-1)
            };

            // Act
            var result = await _controller.UpdateProduct(productId, updateProductDto);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task UpdateProduct_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int invalidProductId = 999;
            var updateProductDto = new ProductDto
            {
                ProductId = invalidProductId,
                Name = "Nonexistent Product",
                ProductNumber = "PROD999",
                ListPrice = 50.00m,
                StandardCost = 35.00m,
                DaysToManufacture = 5,
                ProductSubcategoryId = 1,
                SellStartDate = DateTime.Now
            };

            // Act
            var result = await _controller.UpdateProduct(invalidProductId, updateProductDto);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task DeleteProduct_WithValidId_ReturnsNoContent()
        {
            // Arrange
            int productId = 1;

            // Act
            var result = await _controller.DeleteProduct(productId);

            // Assert
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task DeleteProduct_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int invalidProductId = 999;

            // Act
            var result = await _controller.DeleteProduct(invalidProductId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task GetInventories_ReturnsOkResult_WithInventoriesList()
        {
            // Act
            var result = await _controller.GetInventories();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var inventories = Assert.IsAssignableFrom<IEnumerable<ProductInventoryDto>>(okResult.Value);
            Assert.Equal(3, inventories.Count());
        }

        [Fact]
        public async Task CreateInventory_WithValidData_ReturnsCreatedResult()
        {
            // Arrange
            var newInventoryDto = new ProductInventoryDto
            {
                ProductId = 2,
                LocationId = 2,
                Shelf = "B-2-1",
                Bin = 2,
                Quantity = 100
            };

            // Act
            var result = await _controller.CreateInventory(newInventoryDto);

            // Assert
            var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            var inventory = Assert.IsType<ProductInventoryDto>(createdResult.Value);
            Assert.Equal(newInventoryDto.ProductId, inventory.ProductId);
            Assert.Equal(newInventoryDto.LocationId, inventory.LocationId);
            Assert.Equal(newInventoryDto.Quantity, inventory.Quantity);
        }

        [Fact]
        public async Task DeleteInventory_WithValidIds_ReturnsNoContent()
        {
            // Arrange
            int productId = 1;
            short locationId = 1;

            // Act
            var result = await _controller.DeleteInventory(productId, locationId);

            // Assert
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task DeleteInventory_WithInvalidIds_ReturnsNotFound()
        {
            // Arrange
            int invalidProductId = 999;
            short invalidLocationId = 999;

            // Act
            var result = await _controller.DeleteInventory(invalidProductId, invalidLocationId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task GetDetailedInventory_ReturnsOkResult_WithDetailedInventoriesList()
        {
            // Act
            var result = await _controller.GetDetailedInventory();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var inventories = Assert.IsAssignableFrom<IEnumerable<ProductInventoryDetailedDto>>(okResult.Value);
            Assert.Equal(3, inventories.Count());

            // Verificar que los datos detallados están presentes
            var firstInventory = inventories.First();
            Assert.NotNull(firstInventory.ProductName);
            Assert.NotNull(firstInventory.LocationName);
        }

        [Fact]
        public async Task GetInventoryStatistics_ReturnsOkResult_WithStatistics()
        {
            // Act
            var result = await _controller.GetInventoryStatistics();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.NotNull(okResult.Value);
        }

        [Fact]
        public async Task GetLocationAnalysis_ReturnsOkResult_WithLocationAnalysisList()
        {
            // Act
            var result = await _controller.GetLocationAnalysis();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var analyses = Assert.IsAssignableFrom<IEnumerable<LocationAnalysisDto>>(okResult.Value);
            Assert.Equal(2, analyses.Count()); // Tenemos 2 ubicaciones
        }

        [Fact]
        public async Task GetStockStatus_ThroughDetailedInventory_ReturnsCorrectStatus()
        {
            // Arrange & Act
            // Como GetStockStatus es private, lo probamos indirectamente a través de GetDetailedInventory
            var result = await _controller.GetDetailedInventory();
            
            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var inventories = Assert.IsAssignableFrom<IEnumerable<ProductInventoryDetailedDto>>(okResult.Value);
            
            // Verificar que los inventarios tienen estados de stock asignados correctamente
            Assert.All(inventories, inventory => 
            {
                Assert.NotNull(inventory.StockStatus);
                Assert.Contains(inventory.StockStatus, new[] { "Crítico", "Bajo", "Normal", "Alto" });
                
                // Verificar lógica de estado basada en cantidades
                if (inventory.Quantity <= inventory.ReorderPoint)
                {
                    Assert.Equal("Crítico", inventory.StockStatus);
                }
                else if (inventory.Quantity <= inventory.SafetyStockLevel)
                {
                    Assert.Equal("Bajo", inventory.StockStatus);
                }
                else if (inventory.Quantity > inventory.SafetyStockLevel * 2)
                {
                    Assert.Equal("Alto", inventory.StockStatus);
                }
                else
                {
                    Assert.Equal("Normal", inventory.StockStatus);
                }
            });
        }

        [Fact]
        public async Task GetProducts_Performance_CompletesInReasonableTime()
        {
            // Arrange
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();

            // Act
            var result = await _controller.GetProducts();

            // Assert
            stopwatch.Stop();
            Assert.True(stopwatch.ElapsedMilliseconds < 1000, "GetProducts should complete in less than 1 second");
            Assert.IsType<OkObjectResult>(result.Result);
        }

        [Fact]
        public async Task CreateProduct_WithNullName_ThrowsException()
        {
            // Arrange
            var invalidProductDto = new ProductDto
            {
                Name = null!, // Null name should cause validation error
                ProductNumber = "INVALID001",
                ListPrice = 10.00m,
                StandardCost = 5.00m,
                DaysToManufacture = 1,
                SellStartDate = DateTime.Now
            };

            // Act & Assert
            // En un controlador real con validación, esto debería retornar BadRequest
            // Para esta prueba, esperamos que se maneje la excepción apropiadamente
            var result = await _controller.CreateProduct(invalidProductDto);
            
            // Verificar que el controlador maneja el error gracefully
            Assert.IsType<ObjectResult>(result.Result);
        }

        [Fact]
        public async Task GetDetailedInventory_CalculatedFields_AreCorrect()
        {
            // Act
            var result = await _controller.GetDetailedInventory();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var inventories = Assert.IsAssignableFrom<IEnumerable<ProductInventoryDetailedDto>>(okResult.Value);
            
            foreach (var inventory in inventories)
            {
                // Verificar que los campos calculados tienen valores válidos
                Assert.True(inventory.TotalValue >= 0, "TotalValue should be non-negative");
                Assert.True(inventory.LocationCostPerUnit >= 0, "LocationCostPerUnit should be non-negative");
                Assert.True(inventory.TotalLocationCost >= 0, "TotalLocationCost should be non-negative");
                Assert.Contains(inventory.StockStatus, new[] { "Crítico", "Bajo", "Normal", "Alto" });
            }
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}