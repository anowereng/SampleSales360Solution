# Controllers Reorganization

This document describes the reorganized controller structure for better maintainability and separation of concerns.

## New Folder Structure

```
Controllers/
??? Products/
?   ??? ProductController.cs               # Standard CRUD operations
?   ??? ProductQueryController.cs          # EF Core LINQ join operations
?   ??? ProductStoredProcController.cs     # Stored procedure operations
??? Brands/
?   ??? BrandController.cs                 # Brand CRUD operations
??? SubBrands/
?   ??? SubBrandController.cs              # SubBrand CRUD operations
??? ProductController.cs                   # DEPRECATED - kept for backward compatibility

DTOs/
??? Products/
?   ??? ProductRequestDtos.cs              # Request DTOs for complex filtering
??? ProductDto.cs                          # Standard Product DTOs
??? BrandDto.cs                            # Standard Brand DTOs
??? SubBrandDto.cs                         # Standard SubBrand DTOs
```

## Controller Responsibilities

### ProductController (Controllers/Products/ProductController.cs)
- **Route**: `/api/product`
- **Purpose**: Standard CRUD operations for products
- **Endpoints**:
  - GET `/api/product` - Get all products
  - GET `/api/product/{id}` - Get product by ID
  - POST `/api/product` - Create product
  - PUT `/api/product/{id}` - Update product
  - DELETE `/api/product/{id}` - Delete product
  - And other basic operations (search, paging, etc.)

### ProductQueryController (Controllers/Products/ProductQueryController.cs)
- **Route**: `/api/product-query`
- **Purpose**: Complex queries using EF Core LINQ joins
- **Endpoints**:
  - GET `/api/product-query/active-join` - Active products with joins
  - GET `/api/product-query/paged-join` - Paginated products with joins
  - POST `/api/product-query/active-join/filter` - Complex filtering
  - And other advanced query operations

### ProductStoredProcController (Controllers/Products/ProductStoredProcController.cs)
- **Route**: `/api/product-sp`
- **Purpose**: Operations using stored procedures
- **Endpoints**:
  - GET `/api/product-sp/active` - Active products via stored procedure
  - POST `/api/product-sp/active/filter` - Complex filtering via stored procedure

### BrandController (Controllers/Brands/BrandController.cs)
- **Route**: `/api/brand`
- **Purpose**: Brand CRUD operations
- **Endpoints**: Standard CRUD operations for brands

### SubBrandController (Controllers/SubBrands/SubBrandController.cs)
- **Route**: `/api/subbrand`
- **Purpose**: SubBrand CRUD operations
- **Endpoints**: Standard CRUD operations for sub-brands

## Request DTOs

All complex request DTOs have been moved to `DTOs/Products/ProductRequestDtos.cs`:

- `ActiveProductsFilterRequest` - For filtering active products
- `PaginatedProductsAdvancedRequest` - For advanced pagination with filtering
- `StoredProcedureFilterRequest` - For stored procedure filtering

## Benefits of This Structure

1. **Separation of Concerns**: Each controller has a clear, single responsibility
2. **Better Maintainability**: Easier to maintain and update specific functionality
3. **Improved Organization**: Related functionality is grouped together
4. **Scalability**: Easy to add new specialized controllers
5. **Clean DTOs**: Request DTOs are properly organized and documented
6. **Backward Compatibility**: Original ProductController remains (marked as deprecated)

## Migration Guide

### For Developers
- Use the new specialized controllers instead of the monolithic ProductController
- Import DTOs from `SampleSales360Solution.DTOs.Products` namespace
- Update any references to the old controller structure

### For API Consumers
- Most existing endpoints will continue to work (backward compatibility)
- New endpoints are available with cleaner routes
- Consider migrating to the new endpoints for better performance and clarity

## Naming Conventions

- **Folders**: PascalCase, plural (e.g., `Products`, `Brands`)
- **Controllers**: PascalCase with descriptive suffixes (e.g., `ProductController`, `ProductQueryController`)
- **Routes**: kebab-case (e.g., `product-query`, `product-sp`)
- **DTOs**: Clear, descriptive names with `Request` or `Response` suffixes

This reorganization provides a solid foundation for future development and maintenance.