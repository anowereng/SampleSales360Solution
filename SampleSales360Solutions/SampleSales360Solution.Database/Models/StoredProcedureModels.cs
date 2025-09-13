namespace SampleSales360Solution.Database.Models
{
    /// <summary>
    /// Represents a stored procedure result for GetActiveAllProducts
    /// </summary>
    public class ActiveProductResult
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string ProductDescription { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string Category { get; set; } = string.Empty;
        public bool ProductIsActive { get; set; }
        public DateTime ProductCreated { get; set; }
        public string ProductCreatedBy { get; set; } = string.Empty;

        // Brand Info
        public int BrandId { get; set; }
        public string BrandName { get; set; } = string.Empty;
        public string BrandDescription { get; set; } = string.Empty;
        public string BrandCountry { get; set; } = string.Empty;
        public string BrandWebsite { get; set; } = string.Empty;
        public bool BrandIsActive { get; set; }

        // SubBrand Info (nullable)
        public int? SubBrandId { get; set; }
        public string? SubBrandName { get; set; }
        public string? SubBrandDescription { get; set; }
        public string? SubBrandCategory { get; set; }
        public bool? SubBrandIsActive { get; set; }
    }

    /// <summary>
    /// Parameters for GetActiveAllProducts stored procedure
    /// </summary>
    public class GetActiveAllProductsParameters
    {
        public string? BrandIds { get; set; } // Comma-separated list
        public string? SubBrandIds { get; set; } // Comma-separated list
        public string? Categories { get; set; } // Comma-separated list
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public string? SearchTerm { get; set; }
        public string? SortBy { get; set; } = "ProductName";
        public bool SortDescending { get; set; } = false;
        public int? Page { get; set; }
        public int? PageSize { get; set; }
    }

    /// <summary>
    /// Stored procedure metadata
    /// </summary>
    public class StoredProcedureInfo
    {
        public string Name { get; set; } = string.Empty;
        public string SqlContent { get; set; } = string.Empty;
        public string Version { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public string Description { get; set; } = string.Empty;
    }
}