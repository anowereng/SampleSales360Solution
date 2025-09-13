using System.ComponentModel.DataAnnotations;

namespace SampleSales360Solution.Entities
{
    public abstract class BaseAuditEntity
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string CreatedBy { get; set; } = string.Empty;
        
        [Required]
        public DateTime Created { get; set; }
        
        [MaxLength(100)]
        public string? UpdatedBy { get; set; }
        
        public DateTime? Updated { get; set; }
    }
}