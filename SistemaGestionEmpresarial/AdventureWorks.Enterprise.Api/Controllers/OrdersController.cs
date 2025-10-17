using AdventureWorks.Enterprise.Api.Data;
using AdventureWorks.Enterprise.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Data.Common;
using System.Collections.Generic;

namespace AdventureWorks.Enterprise.Api.Controllers
{
    /// <summary>
    /// Controlador para la gestión de órdenes de venta y sus detalles.
    /// Proporciona endpoints para operaciones CRUD sobre las órdenes de venta,
    /// incluyendo información de clientes y vendedores asociados.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly AdventureWorksDbContext _context;
        private readonly ILogger<OrdersController> _logger;

        /// <summary>
        /// Inicializa una nueva instancia del controlador de órdenes.
        /// </summary>
        /// <param name="context">Contexto de base de datos de AdventureWorks.</param>
        /// <param name="logger">Logger para registrar eventos y errores.</param>
        public OrdersController(AdventureWorksDbContext context, ILogger<OrdersController> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Obtiene todas las órdenes de venta con información completa de cliente y vendedor.
        /// </summary>
        /// <returns>Lista de órdenes de venta con información de cliente y vendedor.</returns>
        /// <response code="200">Retorna la lista de órdenes con información completa.</response>
        /// <response code="500">Error interno del servidor.</response>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SalesOrderHeaderDto>>> GetOrders()
        {
            try
            {
                _logger.LogInformation("Obteniendo órdenes con información de cliente y vendedor");

                // Usar consulta SQL directa con joins para obtener información completa
                var ordersData = await _context.Database.SqlQueryRaw<SalesOrderHeaderTempDto>(@"
                    SELECT 
                        soh.SalesOrderID,
                        soh.OrderDate,
                        soh.DueDate,
                        soh.CustomerID,
                        soh.SubTotal,
                        soh.TaxAmt,
                        soh.Freight,
                        soh.TotalDue,
                        soh.Status,
                        soh.SalesPersonID,
                        -- Información del cliente
                        ISNULL(LTRIM(RTRIM(CONCAT(cp.FirstName, ' ', ISNULL(cp.MiddleName, ''), ' ', cp.LastName))), 'Cliente no disponible') as CustomerName,
                        ISNULL(c.AccountNumber, 'N/A') as CustomerAccountNumber,
                        -- Información del vendedor
                        ISNULL(LTRIM(RTRIM(CONCAT(sp.FirstName, ' ', ISNULL(sp.MiddleName, ''), ' ', sp.LastName))), 'Sin asignar') as SalesPersonName
                    FROM Sales.SalesOrderHeader soh
                    -- Join con Customer
                    LEFT JOIN Sales.Customer c ON soh.CustomerID = c.CustomerID
                    -- Join con Person del Customer
                    LEFT JOIN Person.Person cp ON c.PersonID = cp.BusinessEntityID
                    -- Join con SalesPerson
                    LEFT JOIN Sales.SalesPerson sales ON soh.SalesPersonID = sales.BusinessEntityID
                    -- Join con Employee para obtener información del vendedor
                    LEFT JOIN HumanResources.Employee emp ON sales.BusinessEntityID = emp.BusinessEntityID
                    -- Join con Person del SalesPerson
                    LEFT JOIN Person.Person sp ON emp.BusinessEntityID = sp.BusinessEntityID
                    ORDER BY soh.OrderDate DESC").ToListAsync();

                var orders = ordersData.Select(o => new SalesOrderHeaderDto
                {
                    SalesOrderId = o.SalesOrderId,
                    OrderDate = o.OrderDate,
                    DueDate = o.DueDate,
                    CustomerId = o.CustomerId,
                    SubTotal = o.SubTotal,
                    TaxAmt = o.TaxAmt,
                    Freight = o.Freight,
                    TotalDue = o.TotalDue,
                    Status = o.Status,
                    SalesPersonId = o.SalesPersonId,
                    CustomerName = o.CustomerName,
                    CustomerAccountNumber = o.CustomerAccountNumber,
                    SalesPersonName = o.SalesPersonName
                }).ToList();

                _logger.LogInformation("Se obtuvieron {Count} órdenes con información completa", orders.Count);
                return Ok(orders);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener órdenes");
                return StatusCode(500, "Ocurrió un error al obtener las órdenes. Intente más tarde.");
            }
        }

        /// <summary>
        /// Obtiene una orden de venta específica por su ID con información completa.
        /// </summary>
        /// <param name="id">ID de la orden de venta a obtener.</param>
        /// <returns>Orden de venta con información de cliente y vendedor.</returns>
        /// <response code="200">Retorna la orden solicitada con información completa.</response>
        /// <response code="404">La orden no fue encontrada.</response>
        /// <response code="500">Error interno del servidor.</response>
        [HttpGet("{id}")]
        public async Task<ActionResult<SalesOrderHeaderDto>> GetOrder(int id)
        {
            try
            {
                _logger.LogInformation("Obteniendo orden {OrderId} con información completa", id);

                // Usar consulta SQL directa con joins para obtener información completa
                var ordersData = await _context.Database.SqlQueryRaw<SalesOrderHeaderTempDto>(@"
                    SELECT 
                        soh.SalesOrderID,
                        soh.OrderDate,
                        soh.DueDate,
                        soh.CustomerID,
                        soh.SubTotal,
                        soh.TaxAmt,
                        soh.Freight,
                        soh.TotalDue,
                        soh.Status,
                        soh.SalesPersonID,
                        -- Información del cliente
                        ISNULL(LTRIM(RTRIM(CONCAT(cp.FirstName, ' ', ISNULL(cp.MiddleName, ''), ' ', cp.LastName))), 'Cliente no disponible') as CustomerName,
                        ISNULL(c.AccountNumber, 'N/A') as CustomerAccountNumber,
                        -- Información del vendedor
                        ISNULL(LTRIM(RTRIM(CONCAT(sp.FirstName, ' ', ISNULL(sp.MiddleName, ''), ' ', sp.LastName))), 'Sin asignar') as SalesPersonName
                    FROM Sales.SalesOrderHeader soh
                    -- Join con Customer
                    LEFT JOIN Sales.Customer c ON soh.CustomerID = c.CustomerID
                    -- Join con Person del Customer
                    LEFT JOIN Person.Person cp ON c.PersonID = cp.BusinessEntityID
                    -- Join con SalesPerson
                    LEFT JOIN Sales.SalesPerson sales ON soh.SalesPersonID = sales.BusinessEntityID
                    -- Join con Employee para obtener información del vendedor
                    LEFT JOIN HumanResources.Employee emp ON sales.BusinessEntityID = emp.BusinessEntityID
                    -- Join con Person del SalesPerson
                    LEFT JOIN Person.Person sp ON emp.BusinessEntityID = sp.BusinessEntityID
                    WHERE soh.SalesOrderID = {0}", id).ToListAsync();

                var orderData = ordersData.FirstOrDefault();
                if (orderData == null)
                {
                    return NotFound("Orden no encontrada.");
                }

                var order = new SalesOrderHeaderDto
                {
                    SalesOrderId = orderData.SalesOrderId,
                    OrderDate = orderData.OrderDate,
                    DueDate = orderData.DueDate,
                    CustomerId = orderData.CustomerId,
                    SubTotal = orderData.SubTotal,
                    TaxAmt = orderData.TaxAmt,
                    Freight = orderData.Freight,
                    TotalDue = orderData.TotalDue,
                    Status = orderData.Status,
                    SalesPersonId = orderData.SalesPersonId,
                    CustomerName = orderData.CustomerName,
                    CustomerAccountNumber = orderData.CustomerAccountNumber,
                    SalesPersonName = orderData.SalesPersonName
                };

                _logger.LogInformation("Orden {OrderId} obtenida con información completa: Cliente: {Customer}, Vendedor: {SalesPerson}", 
                    id, order.CustomerName, order.SalesPersonName);

                return Ok(order);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener orden");
                return StatusCode(500, "Ocurrió un error al obtener la orden. Intente más tarde.");
            }
        }

        /// <summary>
        /// Crea una nueva orden de venta.
        /// </summary>
        /// <param name="dto">Datos de la orden de venta a crear.</param>
        /// <returns>La orden de venta creada con su ID asignado.</returns>
        /// <response code="201">Orden creada exitosamente.</response>
        /// <response code="400">Datos de entrada inválidos.</response>
        /// <response code="500">Error interno del servidor.</response>
        [HttpPost]
        public async Task<ActionResult<SalesOrderHeaderDto>> CreateOrder(SalesOrderHeaderDto dto)
        {
            try
            {
                var order = new SalesOrderHeader
                {
                    OrderDate = dto.OrderDate,
                    DueDate = dto.DueDate,
                    CustomerId = dto.CustomerId,
                    SubTotal = dto.SubTotal,
                    TaxAmt = dto.TaxAmt,
                    Freight = dto.Freight,
                    Status = dto.Status,
                    RowGuid = Guid.NewGuid(),
                    ModifiedDate = DateTime.Now,
                    OnlineOrderFlag = true,
                    BillToAddressId = 1,
                    ShipToAddressId = 1,
                    ShipMethodId = 1
                };
                _context.SalesOrderHeaders.Add(order);
                await _context.SaveChangesAsync();
                dto.SalesOrderId = order.SalesOrderId;
                return CreatedAtAction(nameof(GetOrder), new { id = order.SalesOrderId }, dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear orden");
                return StatusCode(500, "Ocurrió un error al crear la orden. Intente más tarde.");
            }
        }

        /// <summary>
        /// Actualiza una orden de venta existente.
        /// </summary>
        /// <param name="id">ID de la orden a actualizar.</param>
        /// <param name="dto">Datos actualizados de la orden.</param>
        /// <returns>Resultado de la operación de actualización.</returns>
        /// <response code="204">Orden actualizada exitosamente.</response>
        /// <response code="400">El ID no coincide o datos inválidos.</response>
        /// <response code="404">La orden no fue encontrada.</response>
        /// <response code="500">Error interno del servidor.</response>
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOrder(int id, SalesOrderHeaderDto dto)
        {
            if (id != dto.SalesOrderId)
                return BadRequest("El ID no coincide.");
            try
            {
                var order = await _context.SalesOrderHeaders.FindAsync(id);
                if (order == null)
                    return NotFound("Orden no encontrada.");
                order.OrderDate = dto.OrderDate;
                order.DueDate = dto.DueDate;
                order.CustomerId = dto.CustomerId;
                order.SubTotal = dto.SubTotal;
                order.TaxAmt = dto.TaxAmt;
                order.Freight = dto.Freight;
                order.Status = dto.Status;
                order.ModifiedDate = DateTime.Now;
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar orden");
                return StatusCode(500, "Ocurrió un error al actualizar la orden. Intente más tarde.");
            }
        }

        /// <summary>
        /// Elimina una orden de venta específica.
        /// </summary>
        /// <param name="id">ID de la orden a eliminar.</param>
        /// <returns>Resultado de la operación de eliminación.</returns>
        /// <response code="204">Orden eliminada exitosamente.</response>
        /// <response code="404">La orden no fue encontrada.</response>
        /// <response code="500">Error interno del servidor.</response>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            try
            {
                var order = await _context.SalesOrderHeaders.FindAsync(id);
                if (order == null)
                    return NotFound("Orden no encontrada.");
                _context.SalesOrderHeaders.Remove(order);
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar orden");
                return StatusCode(500, "Ocurrió un error al eliminar la orden. Intente más tarde.");
            }
        }

        /// <summary>
        /// Obtiene los detalles de una orden de venta específica con información de productos.
        /// </summary>
        /// <param name="orderId">ID de la orden de la cual obtener los detalles.</param>
        /// <returns>Lista de detalles de la orden con información del producto.</returns>
        /// <response code="200">Retorna los detalles de la orden con información de productos.</response>
        /// <response code="500">Error interno del servidor.</response>
        [HttpGet("{orderId}/details")]
        public async Task<ActionResult<IEnumerable<SalesOrderDetailDto>>> GetOrderDetails(int orderId)
        {
            try
            {
                _logger.LogInformation("Obteniendo detalles de orden {OrderId} con información de productos", orderId);

                // Usar consulta SQL directa con JOIN para obtener información del producto
                var detailsData = await _context.Database.SqlQueryRaw<SalesOrderDetailTempDto>(@"
                    SELECT 
                        sod.SalesOrderID,
                        sod.SalesOrderDetailID,
                        sod.OrderQty,
                        sod.ProductID,
                        sod.UnitPrice,
                        sod.LineTotal,
                        -- Información del producto
                        ISNULL(p.Name, 'Producto no disponible') as ProductName,
                        ISNULL(p.ProductNumber, 'N/A') as ProductNumber,
                        ISNULL(p.Color, 'N/A') as ProductColor,
                        ISNULL(p.Size, 'N/A') as ProductSize
                    FROM Sales.SalesOrderDetail sod
                    -- Join con Product
                    LEFT JOIN Production.Product p ON sod.ProductID = p.ProductID
                    WHERE sod.SalesOrderID = {0}
                    ORDER BY sod.SalesOrderDetailID", orderId).ToListAsync();

                var details = detailsData.Select(d => new SalesOrderDetailDto
                {
                    SalesOrderId = d.SalesOrderId,
                    SalesOrderDetailId = d.SalesOrderDetailId,
                    OrderQty = d.OrderQty,
                    ProductId = d.ProductId,
                    UnitPrice = d.UnitPrice,
                    LineTotal = d.LineTotal,
                    ProductName = d.ProductName,
                    ProductNumber = d.ProductNumber,
                    ProductColor = d.ProductColor,
                    ProductSize = d.ProductSize
                }).ToList();

                _logger.LogInformation("Se obtuvieron {Count} detalles con información de productos para la orden {OrderId}", details.Count, orderId);
                return Ok(details);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener detalles de orden");
                return StatusCode(500, "Ocurrió un error al obtener los detalles de la orden. Intente más tarde.");
            }
        }

        /// <summary>
        /// Crea un nuevo detalle para una orden de venta específica.
        /// </summary>
        /// <param name="orderId">ID de la orden a la cual agregar el detalle.</param>
        /// <param name="dto">Datos del detalle de orden a crear.</param>
        /// <returns>El detalle de orden creado con su ID asignado.</returns>
        /// <response code="201">Detalle de orden creado exitosamente.</response>
        /// <response code="400">Datos de entrada inválidos.</response>
        /// <response code="500">Error interno del servidor.</response>
        [HttpPost("{orderId}/details")]
        public async Task<ActionResult<SalesOrderDetailDto>> CreateOrderDetail(int orderId, SalesOrderDetailDto dto)
        {
            try
            {
                var detail = new SalesOrderDetail
                {
                    SalesOrderId = orderId,
                    OrderQty = dto.OrderQty,
                    ProductId = dto.ProductId,
                    UnitPrice = dto.UnitPrice,
                    UnitPriceDiscount = 0,
                    SpecialOfferId = 1,
                    RowGuid = Guid.NewGuid(),
                    ModifiedDate = DateTime.Now
                };
                _context.SalesOrderDetails.Add(detail);
                await _context.SaveChangesAsync();
                dto.SalesOrderDetailId = detail.SalesOrderDetailId;
                return CreatedAtAction(nameof(GetOrderDetails), new { orderId }, dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear detalle de orden");
                return StatusCode(500, "Ocurrió un error al crear el detalle de la orden. Intente más tarde.");
            }
        }

        /// <summary>
        /// Elimina un detalle específico de una orden de venta.
        /// </summary>
        /// <param name="orderId">ID de la orden que contiene el detalle.</param>
        /// <param name="detailId">ID del detalle a eliminar.</param>
        /// <returns>Resultado de la operación de eliminación.</returns>
        /// <response code="204">Detalle eliminado exitosamente.</response>
        /// <response code="404">El detalle no fue encontrado.</response>
        /// <response code="500">Error interno del servidor.</response>
        [HttpDelete("{orderId}/details/{detailId}")]
        public async Task<IActionResult> DeleteOrderDetail(int orderId, int detailId)
        {
            try
            {
                var detail = await _context.SalesOrderDetails
                    .FirstOrDefaultAsync(d => d.SalesOrderId == orderId && d.SalesOrderDetailId == detailId);
                if (detail == null)
                    return NotFound("Detalle de orden no encontrado.");
                _context.SalesOrderDetails.Remove(detail);
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar detalle de orden");
                return StatusCode(500, "Ocurrió un error al eliminar el detalle de la orden. Intente más tarde.");
            }
        }

        /// <summary>
        /// Obtiene órdenes de venta con paginación, búsqueda y ordenamiento usando LINQ.
        /// Incluye información completa de cliente y vendedor.
        /// </summary>
        /// <param name="page">Número de página (por defecto: 1).</param>
        /// <param name="pageSize">Tamaño de página (por defecto: 20, máximo: 100).</param>
        /// <param name="search">Término de búsqueda opcional para filtrar resultados.</param>
        /// <param name="sortBy">Campo por el cual ordenar (por defecto: OrderDate).</param>
        /// <param name="sortDescending">Indica si el ordenamiento debe ser descendente (por defecto: true).</param>
        /// <returns>Resultado paginado con órdenes y metadatos de paginación.</returns>
        /// <response code="200">Retorna las órdenes paginadas con información completa.</response>
        /// <response code="500">Error interno del servidor.</response>
        [HttpGet("paginated")]
        public async Task<ActionResult<object>> GetOrdersPaginated(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] string? search = null,
            [FromQuery] string sortBy = "OrderDate",
            [FromQuery] bool sortDescending = true)
        {
            try
            {
                _logger.LogInformation("Obteniendo órdenes paginadas con LINQ - Página: {Page}, Tamaño: {PageSize}, Búsqueda: {Search}", 
                    page, pageSize, search ?? "N/A");

                // Validar parámetros
                if (page < 1) page = 1;
                if (pageSize < 1 || pageSize > 100) pageSize = 20;

                var offset = (page - 1) * pageSize;

                // Construir consulta LINQ con información de cliente y vendedor
                var query = from soh in _context.SalesOrderHeaders
                           join customer in _context.Customers on soh.CustomerId equals customer.CustomerId into customerGroup
                           from c in customerGroup.DefaultIfEmpty()
                           join customerPerson in _context.Persons on c.PersonId equals customerPerson.BusinessEntityId into customerPersonGroup
                           from cp in customerPersonGroup.DefaultIfEmpty()
                           join salesPerson in _context.SalesPersons on soh.SalesPersonId equals salesPerson.BusinessEntityId into salesPersonGroup
                           from sp in salesPersonGroup.DefaultIfEmpty()
                           join employee in _context.Employees on sp.BusinessEntityId equals employee.BusinessEntityId into employeeGroup
                           from emp in employeeGroup.DefaultIfEmpty()
                           join salesPersonData in _context.Persons on emp.BusinessEntityId equals salesPersonData.BusinessEntityId into salesPersonDataGroup
                           from spd in salesPersonDataGroup.DefaultIfEmpty()
                           select new
                           {
                               soh.SalesOrderId,
                               soh.OrderDate,
                               soh.DueDate,
                               soh.CustomerId,
                               soh.SubTotal,
                               soh.TaxAmt,
                               soh.Freight,
                               soh.TotalDue,
                               soh.Status,
                               soh.SalesPersonId,
                               CustomerName = cp != null ? 
                                   (cp.FirstName + " " + (cp.MiddleName ?? "") + " " + cp.LastName).Trim() : 
                                   "Cliente no disponible",
                               CustomerAccountNumber = c != null ? c.AccountNumber ?? "N/A" : "N/A",
                               SalesPersonName = spd != null ? 
                                   (spd.FirstName + " " + (spd.MiddleName ?? "") + " " + spd.LastName).Trim() : 
                                   "Sin asignar"
                           };

                // Aplicar filtro de búsqueda
                if (!string.IsNullOrWhiteSpace(search))
                {
                    query = query.Where(o => 
                        o.SalesOrderId.ToString().Contains(search) ||
                        o.CustomerId.ToString().Contains(search) ||
                        (o.CustomerName != null && o.CustomerName.Contains(search)) ||
                        (o.CustomerAccountNumber != null && o.CustomerAccountNumber.Contains(search)) ||
                        (o.SalesPersonName != null && o.SalesPersonName.Contains(search))
                    );
                }

                // Aplicar ordenamiento
                query = sortBy?.ToLower() switch
                {
                    "customerid" => sortDescending ? 
                        query.OrderByDescending(o => o.CustomerId) : 
                        query.OrderBy(o => o.CustomerId),
                    "customername" => sortDescending ? 
                        query.OrderByDescending(o => o.CustomerName) : 
                        query.OrderBy(o => o.CustomerName),
                    "salespersonname" => sortDescending ? 
                        query.OrderByDescending(o => o.SalesPersonName) : 
                        query.OrderBy(o => o.SalesPersonName),
                    "totaldue" => sortDescending ? 
                        query.OrderByDescending(o => o.TotalDue) : 
                        query.OrderBy(o => o.TotalDue),
                    "status" => sortDescending ? 
                        query.OrderByDescending(o => o.Status) : 
                        query.OrderBy(o => o.Status),
                    _ => sortDescending ? 
                        query.OrderByDescending(o => o.OrderDate) : 
                        query.OrderBy(o => o.OrderDate)
                };

                // Obtener conteo total
                var totalRecords = await query.CountAsync();

                // Obtener datos paginados
                var ordersData = await query
                    .Skip(offset)
                    .Take(pageSize)
                    .ToListAsync();

                // Mapear a DTOs
                var orders = ordersData.Select(o => new SalesOrderHeaderDto
                {
                    SalesOrderId = o.SalesOrderId,
                    OrderDate = o.OrderDate,
                    DueDate = o.DueDate,
                    CustomerId = o.CustomerId,
                    SubTotal = o.SubTotal,
                    TaxAmt = o.TaxAmt,
                    Freight = o.Freight,
                    TotalDue = o.TotalDue,
                    Status = o.Status,
                    SalesPersonId = o.SalesPersonId,
                    CustomerName = o.CustomerName,
                    CustomerAccountNumber = o.CustomerAccountNumber,
                    SalesPersonName = o.SalesPersonName
                }).ToList();

                var totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

                var result = new
                {
                    Data = orders,
                    Pagination = new
                    {
                        CurrentPage = page,
                        PageSize = pageSize,
                        TotalRecords = totalRecords,
                        TotalPages = totalPages,
                        HasPreviousPage = page > 1,
                        HasNextPage = page < totalPages
                    },
                    Debug = new
                    {
                        Message = "Usando Entity Framework LINQ (sin SQL directo)",
                        SearchTerm = search ?? "Sin búsqueda",
                        SortBy = sortBy,
                        SortDescending = sortDescending,
                        ExecutionTime = DateTime.Now,
                        Method = "LINQ_JOINS"
                    }
                };

                _logger.LogInformation("LINQ Query - Página {Page}/{TotalPages} - {Count} órdenes de {Total} totales", 
                    page, totalPages, orders.Count, totalRecords);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener órdenes paginadas con LINQ: {Error}", ex.Message);
                
                // Fallback: intentar método simplificado
                return await GetOrdersPaginatedFallback(page, pageSize, search, sortBy, sortDescending);
            }
        }

        /// <summary>
        /// Método de respaldo para obtener órdenes paginadas cuando el método principal falla.
        /// Utiliza consultas separadas para evitar problemas de JOIN complejos.
        /// </summary>
        /// <param name="page">Número de página.</param>
        /// <param name="pageSize">Tamaño de página.</param>
        /// <param name="search">Término de búsqueda.</param>
        /// <param name="sortBy">Campo de ordenamiento.</param>
        /// <param name="sortDescending">Ordenamiento descendente.</param>
        /// <returns>Resultado paginado simplificado.</returns>
        private async Task<ActionResult<object>> GetOrdersPaginatedFallback(
            int page, int pageSize, string? search, string sortBy, bool sortDescending)
        {
            try
            {
                _logger.LogInformation("Usando método de fallback simplificado - Página: {Page}", page);

                var offset = (page - 1) * pageSize;

                // Consulta simplificada solo con SalesOrderHeader
                var query = _context.SalesOrderHeaders.AsQueryable();

                // Aplicar filtro de búsqueda básico
                if (!string.IsNullOrWhiteSpace(search))
                {
                    query = query.Where(o =>
                        o.SalesOrderId.ToString().Contains(search) ||
                        o.CustomerId.ToString().Contains(search)
                    );
                }

                // Aplicar ordenamiento básico
                query = sortBy?.ToLower() switch
                {
                    "customerid" => sortDescending ?
                        query.OrderByDescending(o => o.CustomerId) :
                        query.OrderBy(o => o.CustomerId),
                    "totaldue" => sortDescending ?
                        query.OrderByDescending(o => o.TotalDue) :
                        query.OrderBy(o => o.TotalDue),
                    "status" => sortDescending ?
                        query.OrderByDescending(o => o.Status) :
                        query.OrderBy(o => o.Status),
                    _ => sortDescending ?
                        query.OrderByDescending(o => o.OrderDate) :
                        query.OrderBy(o => o.OrderDate)
                };

                var totalRecords = await query.CountAsync();
                var ordersData = await query.Skip(offset).Take(pageSize).ToListAsync();

                // Obtener información adicional en consultas separadas para evitar problemas de JOIN
                var orders = new List<SalesOrderHeaderDto>();
                foreach (var order in ordersData)
                {
                    var customerName = "Cliente no disponible";
                    var customerAccountNumber = "N/A";
                    var salesPersonName = "Sin asignar";

                    // Intentar obtener información del cliente de forma segura
                    try
                    {
                        var customer = await _context.Customers
                            .Where(c => c.CustomerId == order.CustomerId)
                            .FirstOrDefaultAsync();

                        if (customer != null)
                        {
                            customerAccountNumber = customer.AccountNumber ?? "N/A";

                            var customerPerson = await _context.Persons
                                .Where(p => p.BusinessEntityId == customer.PersonId)
                                .FirstOrDefaultAsync();

                            if (customerPerson != null)
                            {
                                customerName = $"{customerPerson.FirstName} {customerPerson.MiddleName} {customerPerson.LastName}".Trim();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Error obteniendo información del cliente {CustomerId}", order.CustomerId);
                    }

                    // Intentar obtener información del vendedor de forma segura
                    try
                    {
                        if (order.SalesPersonId.HasValue)
                        {
                            var salesPersonData = await _context.Persons
                                .Where(p => p.BusinessEntityId == order.SalesPersonId.Value)
                                .FirstOrDefaultAsync();

                            if (salesPersonData != null)
                            {
                                salesPersonName = $"{salesPersonData.FirstName} {salesPersonData.MiddleName} {salesPersonData.LastName}".Trim();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Error obteniendo información del vendedor {SalesPersonId}", order.SalesPersonId);
                    }

                    orders.Add(new SalesOrderHeaderDto
                    {
                        SalesOrderId = order.SalesOrderId,
                        OrderDate = order.OrderDate,
                        DueDate = order.DueDate,
                        CustomerId = order.CustomerId,
                        SubTotal = order.SubTotal,
                        TaxAmt = order.TaxAmt,
                        Freight = order.Freight,
                        TotalDue = order.TotalDue,
                        Status = order.Status,
                        SalesPersonId = order.SalesPersonId,
                        CustomerName = customerName,
                        CustomerAccountNumber = customerAccountNumber,
                        SalesPersonName = salesPersonName
                    });
                }

                var totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

                var result = new
                {
                    Data = orders,
                    Pagination = new
                    {
                        CurrentPage = page,
                        PageSize = pageSize,
                        TotalRecords = totalRecords,
                        TotalPages = totalPages,
                        HasPreviousPage = page > 1,
                        HasNextPage = page < totalPages
                    },
                    Debug = new
                    {
                        Message = "Método de fallback - consultas separadas",
                        Method = "FALLBACK_SEPARATE_QUERIES",
                        ExecutionTime = DateTime.Now
                    }
                };

                _logger.LogInformation("Fallback Method - Página {Page}/{TotalPages} - {Count} órdenes procesadas",
                    page, totalPages, orders.Count);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error en método de fallback: {Error}", ex.Message);
                return StatusCode(500, new
                {
                    Error = ex.Message,
                    Type = ex.GetType().Name,
                    Message = "Error en ambos métodos de paginación",
                    Suggestion = "Verifique la configuración de Entity Framework y la base de datos"
                });
            }
        }
    }
}