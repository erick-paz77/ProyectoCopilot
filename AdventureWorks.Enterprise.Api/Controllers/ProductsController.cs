using AdventureWorks.Enterprise.Api.Data;
using AdventureWorks.Enterprise.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AdventureWorks.Enterprise.Api.Controllers
{
    /// <summary>
    /// Controlador para la gestión de productos e inventario en AdventureWorks.
    /// Proporciona operaciones CRUD para productos, inventario y análisis estadísticos.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly AdventureWorksDbContext _context;
        private readonly ILogger<ProductsController> _logger;

        /// <summary>
        /// Inicializa una nueva instancia del controlador ProductsController.
        /// </summary>
        /// <param name="context">Contexto de base de datos de AdventureWorks</param>
        /// <param name="logger">Logger para registro de eventos y errores</param>
        public ProductsController(AdventureWorksDbContext context, ILogger<ProductsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Obtiene todos los productos disponibles en el sistema.
        /// </summary>
        /// <returns>Lista de productos como ProductDto</returns>
        /// <response code="200">Retorna la lista de productos exitosamente</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetProducts()
        {
            try
            {
                var products = await _context.Products
                    .Select(p => new ProductDto
                    {
                        ProductId = p.ProductId,
                        Name = p.Name,
                        ProductNumber = p.ProductNumber,
                        ListPrice = p.ListPrice,
                        StandardCost = p.StandardCost,
                        DaysToManufacture = p.DaysToManufacture,
                        ProductSubcategoryId = p.ProductSubcategoryId,
                        SellStartDate = p.SellStartDate
                    }).ToListAsync();
                return Ok(products);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener productos");
                return StatusCode(500, "Ocurrió un error al obtener los productos. Intente más tarde.");
            }
        }

        /// <summary>
        /// Obtiene un producto específico por su ID.
        /// </summary>
        /// <param name="id">ID único del producto</param>
        /// <returns>Producto solicitado como ProductDto</returns>
        /// <response code="200">Retorna el producto solicitado</response>
        /// <response code="404">Producto no encontrado</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDto>> GetProduct(int id)
        {
            try
            {
                var product = await _context.Products.FindAsync(id);
                if (product == null)
                    return NotFound("Producto no encontrado.");
                var dto = new ProductDto
                {
                    ProductId = product.ProductId,
                    Name = product.Name,
                    ProductNumber = product.ProductNumber,
                    ListPrice = product.ListPrice,
                    StandardCost = product.StandardCost,
                    DaysToManufacture = product.DaysToManufacture,
                    ProductSubcategoryId = product.ProductSubcategoryId,
                    SellStartDate = product.SellStartDate
                };
                return Ok(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener producto");
                return StatusCode(500, "Ocurrió un error al obtener el producto. Intente más tarde.");
            }
        }

        /// <summary>
        /// Crea un nuevo producto en el sistema.
        /// </summary>
        /// <param name="dto">Datos del producto a crear</param>
        /// <returns>Producto creado con su ID asignado</returns>
        /// <response code="201">Producto creado exitosamente</response>
        /// <response code="400">Datos de entrada inválidos</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPost]
        public async Task<ActionResult<ProductDto>> CreateProduct(ProductDto dto)
        {
            try
            {
                var product = new Product
                {
                    Name = dto.Name,
                    ProductNumber = dto.ProductNumber,
                    ListPrice = dto.ListPrice,
                    StandardCost = dto.StandardCost,
                    DaysToManufacture = dto.DaysToManufacture,
                    ProductSubcategoryId = dto.ProductSubcategoryId,
                    SellStartDate = dto.SellStartDate,
                    MakeFlag = true,
                    FinishedGoodsFlag = true,
                    SafetyStockLevel = 1,
                    ReorderPoint = 1,
                    RowGuid = Guid.NewGuid(),
                    ModifiedDate = DateTime.Now
                };
                _context.Products.Add(product);
                await _context.SaveChangesAsync();
                dto.ProductId = product.ProductId;
                return CreatedAtAction(nameof(GetProduct), new { id = product.ProductId }, dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear producto");
                return StatusCode(500, "Ocurrió un error al crear el producto. Intente más tarde.");
            }
        }

        /// <summary>
        /// Actualiza un producto existente en el sistema.
        /// </summary>
        /// <param name="id">ID del producto a actualizar</param>
        /// <param name="dto">Nuevos datos del producto</param>
        /// <returns>Resultado de la operación de actualización</returns>
        /// <response code="204">Producto actualizado exitosamente</response>
        /// <response code="400">ID no coincide o datos inválidos</response>
        /// <response code="404">Producto no encontrado</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(int id, ProductDto dto)
        {
            if (id != dto.ProductId)
                return BadRequest("El ID no coincide.");
            try
            {
                var product = await _context.Products.FindAsync(id);
                if (product == null)
                    return NotFound("Producto no encontrado.");
                product.Name = dto.Name;
                product.ProductNumber = dto.ProductNumber;
                product.ListPrice = dto.ListPrice;
                product.StandardCost = dto.StandardCost;
                product.DaysToManufacture = dto.DaysToManufacture;
                product.ProductSubcategoryId = dto.ProductSubcategoryId;
                product.SellStartDate = dto.SellStartDate;
                product.ModifiedDate = DateTime.Now;
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar producto");
                return StatusCode(500, "Ocurrió un error al actualizar el producto. Intente más tarde.");
            }
        }

        /// <summary>
        /// Elimina un producto del sistema.
        /// </summary>
        /// <param name="id">ID del producto a eliminar</param>
        /// <returns>Resultado de la operación de eliminación</returns>
        /// <response code="204">Producto eliminado exitosamente</response>
        /// <response code="404">Producto no encontrado</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            try
            {
                var product = await _context.Products.FindAsync(id);
                if (product == null)
                    return NotFound("Producto no encontrado.");
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar producto");
                return StatusCode(500, "Ocurrió un error al eliminar el producto. Intente más tarde.");
            }
        }

        /// <summary>
        /// Obtiene todos los registros de inventario básicos.
        /// </summary>
        /// <returns>Lista de inventarios como ProductInventoryDto</returns>
        /// <response code="200">Retorna la lista de inventarios exitosamente</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet("inventory")]
        public async Task<ActionResult<IEnumerable<ProductInventoryDto>>> GetInventories()
        {
            try
            {
                var inventories = await _context.ProductInventories
                    .Select(i => new ProductInventoryDto
                    {
                        ProductId = i.ProductId,
                        LocationId = i.LocationId,
                        Shelf = i.Shelf,
                        Bin = i.Bin,
                        Quantity = i.Quantity
                    }).ToListAsync();
                return Ok(inventories);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener inventario");
                return StatusCode(500, "Ocurrió un error al obtener el inventario. Intente más tarde.");
            }
        }

        /// <summary>
        /// Crea un nuevo registro de inventario.
        /// </summary>
        /// <param name="dto">Datos del inventario a crear</param>
        /// <returns>Registro de inventario creado</returns>
        /// <response code="201">Inventario creado exitosamente</response>
        /// <response code="400">Datos de entrada inválidos</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPost("inventory")]
        public async Task<ActionResult<ProductInventoryDto>> CreateInventory(ProductInventoryDto dto)
        {
            try
            {
                var inventory = new ProductInventory
                {
                    ProductId = dto.ProductId,
                    LocationId = dto.LocationId,
                    Shelf = dto.Shelf,
                    Bin = dto.Bin,
                    Quantity = dto.Quantity,
                    RowGuid = Guid.NewGuid(),
                    ModifiedDate = DateTime.Now
                };
                _context.ProductInventories.Add(inventory);
                await _context.SaveChangesAsync();
                return CreatedAtAction(nameof(GetInventories), new { }, dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear inventario");
                return StatusCode(500, "Ocurrió un error al crear el inventario. Intente más tarde.");
            }
        }

        /// <summary>
        /// Elimina un registro de inventario específico.
        /// </summary>
        /// <param name="productId">ID del producto</param>
        /// <param name="locationId">ID de la ubicación</param>
        /// <returns>Resultado de la operación de eliminación</returns>
        /// <response code="204">Inventario eliminado exitosamente</response>
        /// <response code="404">Inventario no encontrado</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpDelete("inventory/{productId}/{locationId}")]
        public async Task<IActionResult> DeleteInventory(int productId, short locationId)
        {
            try
            {
                var inventory = await _context.ProductInventories
                    .FirstOrDefaultAsync(i => i.ProductId == productId && i.LocationId == locationId);
                if (inventory == null)
                    return NotFound("Inventario no encontrado.");
                _context.ProductInventories.Remove(inventory);
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar inventario");
                return StatusCode(500, "Ocurrió un error al eliminar el inventario. Intente más tarde.");
            }
        }

        /// <summary>
        /// Obtiene inventario detallado con información completa de productos, ubicaciones y estadísticas calculadas.
        /// Incluye datos de productos, subcategorías, ubicaciones y métricas de stock.
        /// </summary>
        /// <returns>Lista detallada de inventarios con información expandida</returns>
        /// <response code="200">Retorna el inventario detallado exitosamente</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet("inventory/detailed")]
        public async Task<ActionResult<IEnumerable<ProductInventoryDetailedDto>>> GetDetailedInventory()
        {
            try
            {
                _logger.LogInformation("Obteniendo inventario detallado con información completa de productos y ubicaciones");

                // Consulta SQL optimizada con JOINs para información completa incluyendo Location
                var inventoryData = await _context.Database.SqlQueryRaw<ProductInventoryTempDto>(@"
                    SELECT 
                        pi.ProductID,
                        pi.LocationID,
                        pi.Shelf,
                        pi.Bin,
                        pi.Quantity,
                        -- Información del producto
                        ISNULL(p.Name, 'Producto no disponible') as ProductName,
                        ISNULL(p.ProductNumber, 'N/A') as ProductNumber,
                        ISNULL(p.Color, 'N/A') as ProductColor,
                        ISNULL(p.Size, 'N/A') as ProductSize,
                        p.ListPrice,
                        p.StandardCost,
                        p.SafetyStockLevel,
                        p.ReorderPoint,
                        p.DaysToManufacture,
                        -- Información de subcategoría
                        ISNULL(psc.Name, 'Sin categoría') as SubcategoryName,
                        -- Información de ubicación (NUEVO)
                        ISNULL(l.Name, 'Ubicación no disponible') as LocationName,
                        ISNULL(l.CostRate, 0) as LocationCostRate,
                        ISNULL(l.Availability, 0) as LocationAvailability
                    FROM Production.ProductInventory pi
                    -- Join con Product
                    LEFT JOIN Production.Product p ON pi.ProductID = p.ProductID
                    -- Join con Production.ProductSubcategory
                    LEFT JOIN Production.ProductSubcategory psc ON p.ProductSubcategoryID = psc.ProductSubcategoryID
                    -- Join con Production.Location (NUEVO)
                    LEFT JOIN Production.Location l ON pi.LocationID = l.LocationID
                    ORDER BY pi.ProductID, pi.LocationID").ToListAsync();

                var inventories = inventoryData.Select(i => new ProductInventoryDetailedDto
                {
                    ProductId = i.ProductId,
                    LocationId = i.LocationId,
                    Shelf = i.Shelf,
                    Bin = i.Bin,
                    Quantity = i.Quantity,
                    ProductName = i.ProductName,
                    ProductNumber = i.ProductNumber,
                    ProductColor = i.ProductColor,
                    ProductSize = i.ProductSize,
                    ListPrice = i.ListPrice ?? 0,
                    StandardCost = i.StandardCost ?? 0,
                    SafetyStockLevel = i.SafetyStockLevel ?? 0,
                    ReorderPoint = i.ReorderPoint ?? 0,
                    DaysToManufacture = i.DaysToManufacture ?? 0,
                    SubcategoryName = i.SubcategoryName,
                    // Nuevos campos de ubicación
                    LocationName = i.LocationName,
                    LocationCostRate = i.LocationCostRate,
                    LocationAvailability = i.LocationAvailability,
                    // Campos calculados
                    StockStatus = GetStockStatus(i.Quantity, i.SafetyStockLevel ?? 0, i.ReorderPoint ?? 0),
                    TotalValue = (i.Quantity * (i.StandardCost ?? 0)),
                    NeedsReorder = i.Quantity <= (i.ReorderPoint ?? 0),
                    // Nuevos campos calculados
                    LocationCostPerUnit = (i.LocationCostRate * (i.DaysToManufacture ?? 0) / 24.0m), // Costo por unidad basado en horas
                    TotalLocationCost = (i.Quantity * i.LocationCostRate * (i.DaysToManufacture ?? 0) / 24.0m)
                }).ToList();

                _logger.LogInformation("Se obtuvieron {Count} registros de inventario con información completa de ubicaciones", inventories.Count);
                return Ok(inventories);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener inventario detallado");
                return StatusCode(500, "Ocurrió un error al obtener el inventario detallado. Intente más tarde.");
            }
        }

        /// <summary>
        /// Obtiene estadísticas consolidadas del inventario incluyendo métricas de productos y ubicaciones.
        /// Calcula totales, promedios y contadores de estado de stock.
        /// </summary>
        /// <returns>Objeto con estadísticas completas del inventario</returns>
        /// <response code="200">Retorna las estadísticas exitosamente</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet("inventory/statistics")]
        public async Task<ActionResult<object>> GetInventoryStatistics()
        {
            try
            {
                _logger.LogInformation("Obteniendo estadísticas del inventario con información de ubicaciones");

                var stats = await _context.Database.SqlQueryRaw<InventoryStatisticsDto>(@"
                    SELECT 
                        COUNT(*) as TotalProducts,
                        SUM(pi.Quantity) as TotalQuantity,
                        SUM(pi.Quantity * p.StandardCost) as TotalValue,
                        COUNT(CASE WHEN pi.Quantity <= p.ReorderPoint THEN 1 END) as ProductsNeedingReorder,
                        COUNT(CASE WHEN pi.Quantity <= p.SafetyStockLevel THEN 1 END) as LowStockProducts,
                        AVG(CAST(pi.Quantity as FLOAT)) as AverageQuantity,
                        -- Nuevas estadísticas de ubicación
                        COUNT(DISTINCT pi.LocationID) as TotalLocations,
                        AVG(CAST(l.CostRate as FLOAT)) as AverageCostRate,
                        SUM(l.Availability) as TotalAvailability
                    FROM Production.ProductInventory pi
                    LEFT JOIN Production.Product p ON pi.ProductID = p.ProductID
                    LEFT JOIN Production.Location l ON pi.LocationID = l.LocationID").ToListAsync();

                var result = stats.FirstOrDefault();
                
                _logger.LogInformation("Estadísticas de inventario con ubicaciones calculadas exitosamente");
                return Ok(result ?? new InventoryStatisticsDto());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al calcular estadísticas del inventario");
                return StatusCode(500, "Error al obtener estadísticas del inventario.");
            }
        }

        /// <summary>
        /// Obtiene análisis detallado por ubicación incluyendo métricas de productos y valores por ubicación.
        /// Agrupa la información por ubicación con estadísticas calculadas.
        /// </summary>
        /// <returns>Lista de análisis por ubicación</returns>
        /// <response code="200">Retorna el análisis por ubicación exitosamente</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet("inventory/locations-analysis")]
        public async Task<ActionResult<IEnumerable<LocationAnalysisDto>>> GetLocationAnalysis()
        {
            try
            {
                _logger.LogInformation("Obteniendo análisis por ubicación");

                var locationData = await _context.Database.SqlQueryRaw<LocationAnalysisDto>(@"
                    SELECT 
                        l.LocationID,
                        l.Name as LocationName,
                        l.CostRate,
                        l.Availability,
                        COUNT(pi.ProductID) as ProductCount,
                        SUM(pi.Quantity) as TotalQuantity,
                        SUM(pi.Quantity * p.StandardCost) as TotalValue,
                        AVG(CAST(pi.Quantity as FLOAT)) as AverageQuantity
                    FROM Production.Location l
                    LEFT JOIN Production.ProductInventory pi ON l.LocationID = pi.LocationID
                    LEFT JOIN Production.Product p ON pi.ProductID = p.ProductID
                    GROUP BY l.LocationID, l.Name, l.CostRate, l.Availability
                    ORDER BY TotalValue DESC").ToListAsync();

                _logger.LogInformation("Se obtuvieron {Count} ubicaciones para análisis", locationData.Count);
                return Ok(locationData);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener análisis por ubicación");
                return StatusCode(500, "Error al obtener análisis por ubicación.");
            }
        }

        /// <summary>
        /// Determina el estado del stock basado en cantidad actual, nivel de seguridad y punto de reorden.
        /// </summary>
        /// <param name="quantity">Cantidad actual en stock</param>
        /// <param name="safetyStockLevel">Nivel mínimo de seguridad</param>
        /// <param name="reorderPoint">Punto de reorden</param>
        /// <returns>Estado del stock: "Crítico", "Bajo", "Normal" o "Alto"</returns>
        private static string GetStockStatus(short quantity, short safetyStockLevel, short reorderPoint)
        {
            if (quantity <= reorderPoint)
                return "Crítico";
            else if (quantity <= safetyStockLevel)
                return "Bajo";
            else if (quantity > safetyStockLevel * 2)
                return "Alto";
            else
                return "Normal";
        }
    }
}