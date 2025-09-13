using Microsoft.AspNetCore.Mvc;
using SampleSales360Solution.DTOs;
using SampleSales360Solution.Models;
using SampleSales360Solution.Services;

namespace SampleSales360Solution.Controllers.SubBrands
{
    /// <summary>
    /// Controller for SubBrand CRUD operations
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class SubBrandController : ControllerBase
    {
        private readonly ISubBrandService _subBrandService;

        public SubBrandController(ISubBrandService subBrandService)
        {
            _subBrandService = subBrandService;
        }

        /// <summary>
        /// Get all sub-brands
        /// GET /api/subbrand
        /// </summary>
        [HttpGet]
        public async Task<ApiResponse> GetAllSubBrands()
        {
            return await _subBrandService.GetAllSubBrandsAsync();
        }

        /// <summary>
        /// Get sub-brand by ID
        /// GET /api/subbrand/{id}
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ApiResponse> GetSubBrandById(int id)
        {
            return await _subBrandService.GetSubBrandByIdAsync(id);
        }

        /// <summary>
        /// Get all active sub-brands
        /// GET /api/subbrand/active
        /// </summary>
        [HttpGet("active")]
        public async Task<ApiResponse> GetActiveSubBrands()
        {
            return await _subBrandService.GetActiveSubBrandsAsync();
        }

        /// <summary>
        /// Get sub-brands by brand ID
        /// GET /api/subbrand/brand/{brandId}
        /// </summary>
        [HttpGet("brand/{brandId}")]
        public async Task<ApiResponse> GetSubBrandsByBrandId(int brandId)
        {
            return await _subBrandService.GetSubBrandsByBrandIdAsync(brandId);
        }

        /// <summary>
        /// Get sub-brands by category
        /// GET /api/subbrand/category/{category}
        /// </summary>
        [HttpGet("category/{category}")]
        public async Task<ApiResponse> GetSubBrandsByCategory(string category)
        {
            return await _subBrandService.GetSubBrandsByCategoryAsync(category);
        }

        /// <summary>
        /// Search sub-brands
        /// GET /api/subbrand/search?searchTerm=value
        /// </summary>
        [HttpGet("search")]
        public async Task<ApiResponse> SearchSubBrands([FromQuery] string searchTerm)
        {
            return await _subBrandService.SearchSubBrandsAsync(searchTerm);
        }

        /// <summary>
        /// Get paginated sub-brands
        /// GET /api/subbrand/paged?page=1&pageSize=10
        /// </summary>
        [HttpGet("paged")]
        public async Task<ApiResponse> GetPagedSubBrands([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            return await _subBrandService.GetPagedSubBrandsAsync(page, pageSize);
        }

        /// <summary>
        /// Create a new sub-brand
        /// POST /api/subbrand
        /// </summary>
        [HttpPost]
        public async Task<ApiResponse> CreateSubBrand([FromBody] CreateSubBrandDto createSubBrandDto)
        {
            if (!ModelState.IsValid)
                return ApiResponse.ValidationErrorResponse("Invalid sub-brand data");

            return await _subBrandService.CreateSubBrandAsync(createSubBrandDto);
        }

        /// <summary>
        /// Update an existing sub-brand
        /// PUT /api/subbrand/{id}
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ApiResponse> UpdateSubBrand(int id, [FromBody] UpdateSubBrandDto updateSubBrandDto)
        {
            if (!ModelState.IsValid)
                return ApiResponse.ValidationErrorResponse("Invalid sub-brand data");

            return await _subBrandService.UpdateSubBrandAsync(id, updateSubBrandDto);
        }

        /// <summary>
        /// Delete a sub-brand
        /// DELETE /api/subbrand/{id}
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ApiResponse> DeleteSubBrand(int id)
        {
            return await _subBrandService.DeleteSubBrandAsync(id);
        }

        /// <summary>
        /// Get total sub-brand count
        /// GET /api/subbrand/count
        /// </summary>
        [HttpGet("count")]
        public async Task<ApiResponse> GetSubBrandCount()
        {
            return await _subBrandService.GetSubBrandCountAsync();
        }

        /// <summary>
        /// Check if sub-brand exists
        /// GET /api/subbrand/{id}/exists
        /// </summary>
        [HttpGet("{id}/exists")]
        public async Task<ApiResponse> SubBrandExists(int id)
        {
            return await _subBrandService.SubBrandExistsAsync(id);
        }
    }
}