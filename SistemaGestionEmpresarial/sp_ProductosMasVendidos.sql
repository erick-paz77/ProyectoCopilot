USE [AdventureWorks2014]
GO

/****** Object:  StoredProcedure [Sales].[sp_ProductosMasVendidos]    Script Date: 16/10/2025 10:25:00 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO



-- Ventas: Top 10 productos más vendidos
CREATE PROCEDURE [Sales].[sp_ProductosMasVendidos]
(@CantidadProductos smallint = 0)
AS
BEGIN
    SELECT TOP (@CantidadProductos)
        sod.ProductID,
        p.Name AS ProductName,
        SUM(sod.OrderQty) AS TotalSold
    FROM Sales.SalesOrderDetail sod
    INNER JOIN Production.Product p ON sod.ProductID = p.ProductID
    GROUP BY sod.ProductID, p.Name
    ORDER BY TotalSold DESC
END

GO
