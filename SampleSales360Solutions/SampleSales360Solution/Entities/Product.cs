using System.ComponentModel.DataAnnotations;

namespace SampleSales360Solution.Entities
{
    public class Product : BaseAuditEntity
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;
        
        [MaxLength(1000)]
        public string Description { get; set; } = string.Empty;
        
        [Required]
        public decimal Price { get; set; }
        
        [Required]
        public int Stock { get; set; }
        
        [MaxLength(100)]
        public string Category { get; set; } = string.Empty;
        
        public bool IsActive { get; set; } = true;

        // Foreign Keys for Brand and SubBrand relationships
        [Required]
        public int BrandId { get; set; }
        
        public int? SubBrandId { get; set; } // Optional - some products may not have a sub-brand

        // Navigation Properties
        public virtual Brand Brand { get; set; } = null!;
        
        public virtual SubBrand? SubBrand { get; set; }
    }
}