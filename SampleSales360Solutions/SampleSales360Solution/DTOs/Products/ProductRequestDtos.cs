using System.ComponentModel.DataAnnotations;

namespace SampleSales360Solution.DTOs.Products
{
    #region Request DTOs for Complex Filtering

    /// <summary>
    /// Request DTO for active products filtering
    /// </summary>
    public class ActiveProductsFilterRequest
    {
        /// <summary>
        /// List of brand IDs to filter by
        /// </summary>
        public List<int>? BrandIds { get; set; }

        /// <summary>
        /// List of sub-brand IDs to filter by
        /// </summary>
        public List<int>? SubBrandIds { get; set; }

        /// <summary>
        /// List of categories to filter by
        /// </summary>
        public List<string>? Categories { get; set; }

        /// <summary>
        /// Minimum price filter
        /// </summary>
        [Range(0, double.MaxValue, ErrorMessage = "Minimum price must be greater than or equal to 0")]
        public decimal? MinPrice { get; set; }

        /// <summary>
        /// Maximum price filter
        /// </summary>
        [Range(0, double.MaxValue, ErrorMessage = "Maximum price must be greater than or equal to 0")]
        public decimal? MaxPrice { get; set; }
    }

    /// <summary>
    /// Request DTO for advanced paginated products filtering
    /// </summary>
    public class PaginatedProductsAdvancedRequest
    {
        /// <summary>
        /// Page number (starts from 1)
        /// </summary>
        [Range(1, int.MaxValue, ErrorMessage = "Page number must be greater than 0")]
        public int Page { get; set; } = 1;

        /// <summary>
        /// Number of items per page
        /// </summary>
        [Range(1, 100, ErrorMessage = "Page size must be between 1 and 100")]
        public int PageSize { get; set; } = 10;

        /// <summary>
        /// Search term for product name or description
        /// </summary>
        public string? SearchTerm { get; set; }

        /// <summary>
        /// Category to filter by
        /// </summary>
        public string? Category { get; set; }

        /// <summary>
        /// Minimum price filter
        /// </summary>
        [Range(0, double.MaxValue, ErrorMessage = "Minimum price must be greater than or equal to 0")]
        public decimal? MinPrice { get; set; }

        /// <summary>
        /// Maximum price filter
        /// </summary>
        [Range(0, double.MaxValue, ErrorMessage = "Maximum price must be greater than or equal to 0")]
        public decimal? MaxPrice { get; set; }

        /// <summary>
        /// List of brand countries to filter by
        /// </summary>
        public List<string>? BrandCountries { get; set; }

        /// <summary>
        /// Field to sort by (e.g., "name", "price", "created")
        /// </summary>
        public string? SortBy { get; set; } = "name";

        /// <summary>
        /// Whether to sort in descending order
        /// </summary>
        public bool SortDescending { get; set; } = false;

        /// <summary>
        /// Filter by active status
        /// </summary>
        public bool? IsActive { get; set; }

        /// <summary>
        /// List of brand IDs to filter by
        /// </summary>
        public List<int>? BrandIds { get; set; }
    }

    /// <summary>
    /// Request DTO for stored procedure filtering
    /// </summary>
    public class StoredProcedureFilterRequest
    {
        /// <summary>
        /// List of brand IDs to filter by
        /// </summary>
        public List<int>? BrandIds { get; set; }

        /// <summary>
        /// List of sub-brand IDs to filter by
        /// </summary>
        public List<int>? SubBrandIds { get; set; }

        /// <summary>
        /// List of categories to filter by
        /// </summary>
        public List<string>? Categories { get; set; }

        /// <summary>
        /// Minimum price filter
        /// </summary>
        [Range(0, double.MaxValue, ErrorMessage = "Minimum price must be greater than or equal to 0")]
        public decimal? MinPrice { get; set; }

        /// <summary>
        /// Maximum price filter
        /// </summary>
        [Range(0, double.MaxValue, ErrorMessage = "Maximum price must be greater than or equal to 0")]
        public decimal? MaxPrice { get; set; }

        /// <summary>
        /// Search term for product name or description
        /// </summary>
        public string? SearchTerm { get; set; }

        /// <summary>
        /// Field to sort by (e.g., "ProductName", "Price", "Created")
        /// </summary>
        public string? SortBy { get; set; } = "ProductName";

        /// <summary>
        /// Whether to sort in descending order
        /// </summary>
        public bool SortDescending { get; set; } = false;

        /// <summary>
        /// Page number for pagination (optional)
        /// </summary>
        [Range(1, int.MaxValue, ErrorMessage = "Page number must be greater than 0")]
        public int? Page { get; set; }

        /// <summary>
        /// Number of items per page for pagination (optional)
        /// </summary>
        [Range(1, 100, ErrorMessage = "Page size must be between 1 and 100")]
        public int? PageSize { get; set; }
    }

    #endregion
}