using Microsoft.AspNetCore.Mvc;
using SampleSales360Solution.Constants;
using SampleSales360Solution.DTOs;
using SampleSales360Solution.Models;
using SampleSales360Solution.Services;

namespace SampleSales360Solution.Controllers.Products
{
    /// <summary>
    /// Controller for standard Product CRUD operations
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        #region Standard CRUD Endpoints

        /// <summary>
        /// Get all products
        /// GET /api/product
        /// </summary>
        [HttpGet]
        public async Task<ApiResponse> GetAllProducts()
        {
            return await _productService.GetAllProductsAsync();
        }

        /// <summary>
        /// Get product by ID
        /// GET /api/product/{id}
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ApiResponse> GetProductById(int id)
        {
            return await _productService.GetProductByIdAsync(id);
        }

        /// <summary>
        /// Get product details by ID
        /// GET /api/product/{id}/details
        /// </summary>
        [HttpGet("{id}/details")]
        public async Task<ApiResponse> GetProductDetails(int id)
        {
            return await _productService.GetProductDetailByIdAsync(id);
        }

        /// <summary>
        /// Get all active products
        /// GET /api/product/active
        /// </summary>
        [HttpGet("active")]
        public async Task<ApiResponse> GetActiveProducts()
        {
            return await _productService.GetActiveProductsAsync();
        }

        /// <summary>
        /// Get products by brand ID
        /// GET /api/product/brand/{brandId}
        /// </summary>
        [HttpGet("brand/{brandId}")]
        public async Task<ApiResponse> GetProductsByBrand(int brandId)
        {
            return await _productService.GetProductsByBrandIdAsync(brandId);
        }

        /// <summary>
        /// Get products by sub-brand ID
        /// GET /api/product/subbrand/{subBrandId}
        /// </summary>
        [HttpGet("subbrand/{subBrandId}")]
        public async Task<ApiResponse> GetProductsBySubBrand(int subBrandId)
        {
            return await _productService.GetProductsBySubBrandIdAsync(subBrandId);
        }

        /// <summary>
        /// Get products by category
        /// GET /api/product/category/{category}
        /// </summary>
        [HttpGet("category/{category}")]
        public async Task<ApiResponse> GetProductsByCategory(string category)
        {
            return await _productService.GetProductsByCategoryAsync(category);
        }

        /// <summary>
        /// Search products by term
        /// GET /api/product/search?searchTerm=value
        /// </summary>
        [HttpGet("search")]
        public async Task<ApiResponse> SearchProducts([FromQuery] string searchTerm)
        {
            return await _productService.SearchProductsAsync(searchTerm);
        }

        /// <summary>
        /// Get paginated products
        /// GET /api/product/paged?page=1&pageSize=10
        /// </summary>
        [HttpGet("paged")]
        public async Task<ApiResponse> GetPagedProducts([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            return await _productService.GetPagedProductsAsync(page, pageSize);
        }

        /// <summary>
        /// Get paginated products with enhanced options
        /// GET /api/product/paged-enhanced
        /// </summary>
        [HttpGet("paged-enhanced")]
        public async Task<ApiResponse> GetPagedProductsEnhanced([FromQuery] PaginationRequest request)
        {
            return await _productService.GetPagedProductsAsync(request);
        }

        /// <summary>
        /// Get optimized paginated products
        /// GET /api/product/paged-optimized
        /// </summary>
        [HttpGet("paged-optimized")]
        public async Task<ApiResponse> GetPagedProductsOptimized([FromQuery] PaginationRequest request)
        {
            return await _productService.GetPagedProductsOptimizedAsync(request);
        }

        /// <summary>
        /// Create a new product
        /// POST /api/product
        /// </summary>
        [HttpPost]
        public async Task<ApiResponse> CreateProduct([FromBody] CreateProductDto createProductDto)
        {
            if (!ModelState.IsValid)
                return ApiResponse.ValidationErrorResponse(MessageHelper.InvalidEntityData(MessageConstants.Entities.Product));

            return await _productService.CreateProductAsync(createProductDto);
        }

        /// <summary>
        /// Update an existing product
        /// PUT /api/product/{id}
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ApiResponse> UpdateProduct(int id, [FromBody] UpdateProductDto updateProductDto)
        {
            if (!ModelState.IsValid)
                return ApiResponse.ValidationErrorResponse(MessageHelper.InvalidEntityData(MessageConstants.Entities.Product));

            return await _productService.UpdateProductAsync(id, updateProductDto);
        }

        /// <summary>
        /// Delete a product
        /// DELETE /api/product/{id}
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ApiResponse> DeleteProduct(int id)
        {
            return await _productService.DeleteProductAsync(id);
        }

        /// <summary>
        /// Get total product count
        /// GET /api/product/count
        /// </summary>
        [HttpGet("count")]
        public async Task<ApiResponse> GetProductCount()
        {
            return await _productService.GetProductCountAsync();
        }

        /// <summary>
        /// Check if product exists
        /// GET /api/product/{id}/exists
        /// </summary>
        [HttpGet("{id}/exists")]
        public async Task<ApiResponse> ProductExists(int id)
        {
            return await _productService.ProductExistsAsync(id);
        }

        #endregion
    }
}