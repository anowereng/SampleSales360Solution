-- =============================================
-- Author:      SampleSales360Solution
-- Create date: 2024-09-13
-- Description: Get all active products with Brand and SubBrand information
-- Version:     1.0.0
-- =============================================
IF OBJECT_ID('sp_GetActiveAllProducts', 'P') IS NOT NULL
    DROP PROCEDURE sp_GetActiveAllProducts;
GO

CREATE PROCEDURE [dbo].[sp_GetActiveAllProducts]
    @BrandIds NVARCHAR(MAX) = NULL,           -- Comma-separated list of Brand IDs
    @SubBrandIds NVARCHAR(MAX) = NULL,        -- Comma-separated list of SubBrand IDs
    @Categories NVARCHAR(MAX) = NULL,         -- Comma-separated list of Categories
    @MinPrice DECIMAL(18,2) = NULL,           -- Minimum price filter
    @MaxPrice DECIMAL(18,2) = NULL,           -- Maximum price filter
    @SearchTerm NVARCHAR(255) = NULL,         -- Search term for product/brand names
    @SortBy NVARCHAR(50) = 'ProductName',    -- Sort column (ProductName, Price, BrandName, Created)
    @SortDescending BIT = 0,                  -- Sort direction
    @Page INT = NULL,                         -- Page number for pagination
    @PageSize INT = NULL                      -- Page size for pagination
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Declare variables for dynamic SQL
    DECLARE @SQL NVARCHAR(MAX);
    DECLARE @WhereClause NVARCHAR(MAX) = '';
    DECLARE @OrderClause NVARCHAR(MAX) = '';
    DECLARE @PaginationClause NVARCHAR(MAX) = '';
    DECLARE @SelectClause NVARCHAR(MAX);
    
    -- Build the base SELECT clause
    SET @SelectClause = '
    SELECT 
        p.Id AS ProductId,
        p.Name AS ProductName,
        p.Description AS ProductDescription,
        p.Price,
        p.Stock,
        p.Category,
        p.IsActive AS ProductIsActive,
        p.Created AS ProductCreated,
        p.CreatedBy AS ProductCreatedBy,
        
        -- Brand Info
        b.Id AS BrandId,
        b.Name AS BrandName,
        b.Description AS BrandDescription,
        b.Country AS BrandCountry,
        b.Website AS BrandWebsite,
        b.IsActive AS BrandIsActive,
        
        -- SubBrand Info (nullable)
        sb.Id AS SubBrandId,
        sb.Name AS SubBrandName,
        sb.Description AS SubBrandDescription,
        sb.Category AS SubBrandCategory,
        sb.IsActive AS SubBrandIsActive
    FROM Products p
    INNER JOIN Brands b ON p.BrandId = b.Id
    LEFT JOIN SubBrands sb ON p.SubBrandId = sb.Id';
    
    -- Build WHERE clause
    SET @WhereClause = 'WHERE p.IsActive = 1 AND b.IsActive = 1 AND (sb.IsActive = 1 OR sb.Id IS NULL)';
    
    -- Add Brand IDs filter
    IF @BrandIds IS NOT NULL AND LEN(@BrandIds) > 0
    BEGIN
        SET @WhereClause = @WhereClause + ' AND p.BrandId IN (SELECT value FROM STRING_SPLIT(''' + @BrandIds + ''', '',''))';
    END
    
    -- Add SubBrand IDs filter
    IF @SubBrandIds IS NOT NULL AND LEN(@SubBrandIds) > 0
    BEGIN
        SET @WhereClause = @WhereClause + ' AND (p.SubBrandId IN (SELECT value FROM STRING_SPLIT(''' + @SubBrandIds + ''', '','')) OR p.SubBrandId IS NULL)';
    END
    
    -- Add Categories filter
    IF @Categories IS NOT NULL AND LEN(@Categories) > 0
    BEGIN
        SET @WhereClause = @WhereClause + ' AND p.Category IN (SELECT value FROM STRING_SPLIT(''' + @Categories + ''', '',''))';
    END
    
    -- Add Price range filters
    IF @MinPrice IS NOT NULL
    BEGIN
        SET @WhereClause = @WhereClause + ' AND p.Price >= ' + CAST(@MinPrice AS NVARCHAR(20));
    END
    
    IF @MaxPrice IS NOT NULL
    BEGIN
        SET @WhereClause = @WhereClause + ' AND p.Price <= ' + CAST(@MaxPrice AS NVARCHAR(20));
    END
    
    -- Add Search term filter
    IF @SearchTerm IS NOT NULL AND LEN(@SearchTerm) > 0
    BEGIN
        SET @WhereClause = @WhereClause + ' AND (
            p.Name LIKE ''%' + @SearchTerm + '%'' OR 
            p.Description LIKE ''%' + @SearchTerm + '%'' OR 
            b.Name LIKE ''%' + @SearchTerm + '%'' OR 
            b.Description LIKE ''%' + @SearchTerm + '%'' OR 
            (sb.Name IS NOT NULL AND sb.Name LIKE ''%' + @SearchTerm + '%'') OR 
            (sb.Description IS NOT NULL AND sb.Description LIKE ''%' + @SearchTerm + '%'')
        )';
    END
    
    -- Build ORDER BY clause
    IF @SortBy = 'Price'
        SET @OrderClause = 'ORDER BY p.Price';
    ELSE IF @SortBy = 'BrandName'
        SET @OrderClause = 'ORDER BY b.Name, p.Name';
    ELSE IF @SortBy = 'Created'
        SET @OrderClause = 'ORDER BY p.Created';
    ELSE IF @SortBy = 'Stock'
        SET @OrderClause = 'ORDER BY p.Stock';
    ELSE
        SET @OrderClause = 'ORDER BY p.Name, b.Name';
    
    -- Add sort direction
    IF @SortDescending = 1
        SET @OrderClause = @OrderClause + ' DESC';
    ELSE
        SET @OrderClause = @OrderClause + ' ASC';
    
    -- Add pagination if specified
    IF @Page IS NOT NULL AND @PageSize IS NOT NULL AND @Page > 0 AND @PageSize > 0
    BEGIN
        DECLARE @Offset INT = (@Page - 1) * @PageSize;
        SET @PaginationClause = ' OFFSET ' + CAST(@Offset AS NVARCHAR(10)) + ' ROWS FETCH NEXT ' + CAST(@PageSize AS NVARCHAR(10)) + ' ROWS ONLY';
    END
    
    -- Combine all parts
    SET @SQL = @SelectClause + ' ' + @WhereClause + ' ' + @OrderClause + @PaginationClause;
    
    -- Execute the dynamic SQL
    EXEC sp_executesql @SQL;
    
    -- Return total count if pagination is used
    IF @Page IS NOT NULL AND @PageSize IS NOT NULL
    BEGIN
        DECLARE @CountSQL NVARCHAR(MAX);
        SET @CountSQL = 'SELECT COUNT(*) AS TotalCount FROM Products p INNER JOIN Brands b ON p.BrandId = b.Id LEFT JOIN SubBrands sb ON p.SubBrandId = sb.Id ' + @WhereClause;
        EXEC sp_executesql @CountSQL;
    END
END
GO

-- Grant permissions
GRANT EXECUTE ON sp_GetActiveAllProducts TO PUBLIC;
GO

PRINT 'Stored procedure sp_GetActiveAllProducts created successfully.';