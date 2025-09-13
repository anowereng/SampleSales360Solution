using Microsoft.AspNetCore.Mvc;
using SampleSales360Solution.DTOs;
using SampleSales360Solution.Models;
using SampleSales360Solution.Services;

namespace SampleSales360Solution.Controllers.Brands
{
    /// <summary>
    /// Controller for Brand CRUD operations
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class BrandController : ControllerBase
    {
        private readonly IBrandService _brandService;

        public BrandController(IBrandService brandService)
        {
            _brandService = brandService;
        }

        /// <summary>
        /// Get all brands
        /// GET /api/brand
        /// </summary>
        [HttpGet]
        public async Task<ApiResponse> GetAllBrands()
        {
            return await _brandService.GetAllBrandsAsync();
        }

        /// <summary>
        /// Get brand by ID
        /// GET /api/brand/{id}
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ApiResponse> GetBrandById(int id)
        {
            return await _brandService.GetBrandByIdAsync(id);
        }

        /// <summary>
        /// Get all active brands
        /// GET /api/brand/active
        /// </summary>
        [HttpGet("active")]
        public async Task<ApiResponse> GetActiveBrands()
        {
            return await _brandService.GetActiveBrandsAsync();
        }

        /// <summary>
        /// Get brands by country
        /// GET /api/brand/country/{country}
        /// </summary>
        [HttpGet("country/{country}")]
        public async Task<ApiResponse> GetBrandsByCountry(string country)
        {
            return await _brandService.GetBrandsByCountryAsync(country);
        }

        /// <summary>
        /// Search brands
        /// GET /api/brand/search?searchTerm=value
        /// </summary>
        [HttpGet("search")]
        public async Task<ApiResponse> SearchBrands([FromQuery] string searchTerm)
        {
            return await _brandService.SearchBrandsAsync(searchTerm);
        }

        /// <summary>
        /// Get paginated brands
        /// GET /api/brand/paged?page=1&pageSize=10
        /// </summary>
        [HttpGet("paged")]
        public async Task<ApiResponse> GetPagedBrands([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            return await _brandService.GetPagedBrandsAsync(page, pageSize);
        }

        /// <summary>
        /// Get brand with sub-brands
        /// GET /api/brand/{id}/with-subbrands
        /// </summary>
        [HttpGet("{id}/with-subbrands")]
        public async Task<ApiResponse> GetBrandWithSubBrands(int id)
        {
            return await _brandService.GetBrandWithSubBrandsAsync(id);
        }

        /// <summary>
        /// Create a new brand
        /// POST /api/brand
        /// </summary>
        [HttpPost]
        public async Task<ApiResponse> CreateBrand([FromBody] CreateBrandDto createBrandDto)
        {
            if (!ModelState.IsValid)
                return ApiResponse.ValidationErrorResponse("Invalid brand data");

            return await _brandService.CreateBrandAsync(createBrandDto);
        }

        /// <summary>
        /// Update an existing brand
        /// PUT /api/brand/{id}
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ApiResponse> UpdateBrand(int id, [FromBody] UpdateBrandDto updateBrandDto)
        {
            if (!ModelState.IsValid)
                return ApiResponse.ValidationErrorResponse("Invalid brand data");

            return await _brandService.UpdateBrandAsync(id, updateBrandDto);
        }

        /// <summary>
        /// Delete a brand
        /// DELETE /api/brand/{id}
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ApiResponse> DeleteBrand(int id)
        {
            return await _brandService.DeleteBrandAsync(id);
        }

        /// <summary>
        /// Get total brand count
        /// GET /api/brand/count
        /// </summary>
        [HttpGet("count")]
        public async Task<ApiResponse> GetBrandCount()
        {
            return await _brandService.GetBrandCountAsync();
        }

        /// <summary>
        /// Check if brand exists
        /// GET /api/brand/{id}/exists
        /// </summary>
        [HttpGet("{id}/exists")]
        public async Task<ApiResponse> BrandExists(int id)
        {
            return await _brandService.BrandExistsAsync(id);
        }
    }
}