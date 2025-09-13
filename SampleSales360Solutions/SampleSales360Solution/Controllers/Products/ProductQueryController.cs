using Microsoft.AspNetCore.Mvc;
using SampleSales360Solution.DTOs.Products;
using SampleSales360Solution.Models;
using SampleSales360Solution.Services;

namespace SampleSales360Solution.Controllers.Products
{
    /// <summary>
    /// Controller for Product queries using EF Core LINQ joins
    /// </summary>
    [ApiController]
    [Route("api/product-query")]
    public class ProductQueryController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductQueryController(IProductService productService)
        {
            _productService = productService;
        }

        #region EF Core LINQ Join-Based Endpoints

        /// <summary>
        /// Get all active products using EF Core LINQ join with Brand and SubBrand
        /// GET /api/product-query/active-join
        /// </summary>
        [HttpGet("active-join")]
        public async Task<ApiResponse> GetActiveProductsWithJoin()
        {
            return await _productService.GetActiveAllProductsWithJoinAsync();
        }

        /// <summary>
        /// Get active products with advanced filtering using EF Core LINQ join
        /// GET /api/product-query/active-join/filtered?brandIds=1,2&categories=Electronics,Appliances&minPrice=100&maxPrice=1000
        /// </summary>
        [HttpGet("active-join/filtered")]
        public async Task<ApiResponse> GetActiveProductsWithFilteredJoin(
            [FromQuery] int[]? brandIds = null,
            [FromQuery] int[]? subBrandIds = null,
            [FromQuery] string[]? categories = null,
            [FromQuery] decimal? minPrice = null,
            [FromQuery] decimal? maxPrice = null)
        {
            return await _productService.GetActiveAllProductsWithFilteredJoinAsync(
                brandIds?.ToList(),
                subBrandIds?.ToList(),
                categories?.ToList(),
                minPrice,
                maxPrice);
        }

        /// <summary>
        /// Get paginated products using EF Core LINQ join with sorting
        /// GET /api/product-query/paged-join?page=1&pageSize=20&sortBy=price&sortDescending=false&isActive=true&brandIds=1,2
        /// </summary>
        [HttpGet("paged-join")]
        public async Task<ApiResponse> GetPaginatedProductsWithJoin(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? sortBy = "name",
            [FromQuery] bool sortDescending = false,
            [FromQuery] bool? isActive = null,
            [FromQuery] int[]? brandIds = null)
        {
            return await _productService.GetPaginatedProductsWithJoinAsync(
                page, pageSize, sortBy, sortDescending, isActive, brandIds?.ToList());
        }

        /// <summary>
        /// Get paginated products with complex search using EF Core LINQ join
        /// GET /api/product-query/paged-join/search?page=1&pageSize=10&searchTerm=laptop&category=Electronics&minPrice=500&brandCountries=USA,Germany
        /// </summary>
        [HttpGet("paged-join/search")]
        public async Task<ApiResponse> GetPaginatedProductsWithSearchJoin(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? searchTerm = null,
            [FromQuery] string? category = null,
            [FromQuery] decimal? minPrice = null,
            [FromQuery] decimal? maxPrice = null,
            [FromQuery] string[]? brandCountries = null)
        {
            return await _productService.GetPaginatedProductsWithSearchJoinAsync(
                page, pageSize, searchTerm, category, minPrice, maxPrice, brandCountries?.ToList());
        }

        /// <summary>
        /// Get products with brand hierarchy using EF Core LINQ join
        /// GET /api/product-query/brand-hierarchy?includeInactive=false
        /// </summary>
        [HttpGet("brand-hierarchy")]
        public async Task<ApiResponse> GetProductsWithBrandHierarchyJoin([FromQuery] bool includeInactive = false)
        {
            return await _productService.GetProductsWithBrandHierarchyJoinAsync(includeInactive);
        }

        /// <summary>
        /// Alternative POST endpoint for complex filtering (when query parameters get too long)
        /// POST /api/product-query/active-join/filter
        /// </summary>
        [HttpPost("active-join/filter")]
        public async Task<ApiResponse> GetActiveProductsWithFilterPost([FromBody] ActiveProductsFilterRequest request)
        {
            return await _productService.GetActiveAllProductsWithFilteredJoinAsync(
                request.BrandIds,
                request.SubBrandIds,
                request.Categories,
                request.MinPrice,
                request.MaxPrice);
        }

        /// <summary>
        /// Alternative POST endpoint for complex pagination and search
        /// POST /api/product-query/paged-join/advanced
        /// </summary>
        [HttpPost("paged-join/advanced")]
        public async Task<ApiResponse> GetPaginatedProductsWithAdvancedFilter([FromBody] PaginatedProductsAdvancedRequest request)
        {
            return await _productService.GetPaginatedProductsWithSearchJoinAsync(
                request.Page,
                request.PageSize,
                request.SearchTerm,
                request.Category,
                request.MinPrice,
                request.MaxPrice,
                request.BrandCountries);
        }

        #endregion
    }
}