USE [AdventureWorks2014]
GO

/****** Object:  StoredProcedure [HumanResources].[sp_EmpleadosConMasTiempo]    Script Date: 16/10/2025 10:22:35 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- RRHH: Empleados con más tiempo en su departamento actual
CREATE PROCEDURE [HumanResources].[sp_EmpleadosConMasTiempo]
AS
BEGIN
    SELECT TOP 10
        e.BusinessEntityID,
        p.FirstName,
        p.LastName,
        e.JobTitle,
        edh.DepartmentID,
        d.Name AS DepartmentName,
        edh.StartDate,
        DATEDIFF(YEAR, edh.StartDate, GETDATE()) AS YearsInDepartment
    FROM HumanResources.EmployeeDepartmentHistory edh
    INNER JOIN HumanResources.Employee e ON edh.BusinessEntityID = e.BusinessEntityID
    INNER JOIN HumanResources.Department d ON edh.DepartmentID = d.DepartmentID
    INNER JOIN Person.Person p ON e.BusinessEntityID = p.BusinessEntityID
    WHERE edh.EndDate IS NULL
    ORDER BY YearsInDepartment DESC
END

GO