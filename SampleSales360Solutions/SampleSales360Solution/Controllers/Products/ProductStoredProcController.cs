using Microsoft.AspNetCore.Mvc;
using SampleSales360Solution.DTOs.Products;
using SampleSales360Solution.Models;
using SampleSales360Solution.Services;

namespace SampleSales360Solution.Controllers.Products
{
    /// <summary>
    /// Controller for Product operations using stored procedures
    /// </summary>
    [ApiController]
    [Route("api/product-sp")]
    public class ProductStoredProcController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductStoredProcController(IProductService productService)
        {
            _productService = productService;
        }

        #region Stored Procedure-Based Endpoints

        /// <summary>
        /// Get all active products using stored procedure sp_GetActiveAllProducts
        /// GET /api/product-sp/active?brandIds=1,2&categories=Electronics&minPrice=100&maxPrice=1000&searchTerm=laptop&sortBy=Price&sortDescending=false&page=1&pageSize=20
        /// </summary>
        [HttpGet("active")]
        public async Task<ApiResponse> GetActiveProductsStoredProcedure(
            [FromQuery] int[]? brandIds = null,
            [FromQuery] int[]? subBrandIds = null,
            [FromQuery] string[]? categories = null,
            [FromQuery] decimal? minPrice = null,
            [FromQuery] decimal? maxPrice = null,
            [FromQuery] string? searchTerm = null,
            [FromQuery] string? sortBy = "ProductName",
            [FromQuery] bool sortDescending = false,
            [FromQuery] int? page = null,
            [FromQuery] int? pageSize = null)
        {
            return await _productService.GetActiveAllProductsStoredProcedureAsync(
                brandIds?.ToList(),
                subBrandIds?.ToList(),
                categories?.ToList(),
                minPrice,
                maxPrice,
                searchTerm,
                sortBy,
                sortDescending,
                page,
                pageSize);
        }

        /// <summary>
        /// Alternative POST endpoint for complex stored procedure filtering
        /// POST /api/product-sp/active/filter
        /// </summary>
        [HttpPost("active/filter")]
        public async Task<ApiResponse> GetActiveProductsStoredProcedurePost([FromBody] StoredProcedureFilterRequest request)
        {
            return await _productService.GetActiveAllProductsStoredProcedureAsync(
                request.BrandIds,
                request.SubBrandIds,
                request.Categories,
                request.MinPrice,
                request.MaxPrice,
                request.SearchTerm,
                request.SortBy,
                request.SortDescending,
                request.Page,
                request.PageSize);
        }

        #endregion
    }
}