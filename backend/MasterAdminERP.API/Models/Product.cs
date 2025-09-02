using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MasterAdminERP.API.Models
{
    public class Product
    {
        public int ProductId { get; set; }
        
        [Required]
        [MaxLength(50)]
        public string ProductCode { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(200)]
        public string ProductName { get; set; } = string.Empty;
        
        [MaxLength(500)]
        public string? Description { get; set; }
        
        public int? CategoryId { get; set; }
        
        [MaxLength(20)]
        public string UnitOfMeasure { get; set; } = "PCS";
        
        [Column(TypeName = "decimal(18,2)")]
        public decimal? PurchasePrice { get; set; }
        
        [Column(TypeName = "decimal(18,2)")]
        public decimal? SellingPrice { get; set; }
        
        public int MinStockLevel { get; set; } = 0;
        public int MaxStockLevel { get; set; } = 0;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        
        // Navigation properties
        public Category? Category { get; set; }
        public ICollection<Inventory>? Inventory { get; set; }
    }
}
