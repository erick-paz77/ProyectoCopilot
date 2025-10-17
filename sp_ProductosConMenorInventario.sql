USE [AdventureWorks2014]
GO

/****** Object:  StoredProcedure [Production].[sp_ProductosConMenorInventario]    Script Date: 16/10/2025 10:24:10 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


-- Producción: Productos con bajo inventario (cantidad menor a 10)
CREATE PROCEDURE [Production].[sp_ProductosConMenorInventario]
AS
BEGIN
    SELECT
        pi.ProductID,
        p.Name AS ProductName,
        SUM(pi.Quantity) AS TotalQuantity
    FROM Production.ProductInventory pi
    INNER JOIN Production.Product p ON pi.ProductID = p.ProductID
    GROUP BY pi.ProductID, p.Name
    HAVING SUM(pi.Quantity) < 10
    ORDER BY TotalQuantity ASC
END

GO

