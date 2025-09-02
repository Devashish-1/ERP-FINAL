using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MasterAdminERP.API.Models
{
    public class SalesOrder
    {
        public int SalesOrderId { get; set; }
        
        [Required]
        [MaxLength(50)]
        public string SONumber { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(200)]
        public string CustomerName { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(20)]
        public string CustomerType { get; set; } = string.Empty;
        
        [MaxLength(100)]
        [EmailAddress]
        public string? CustomerEmail { get; set; }
        
        [MaxLength(20)]
        public string? CustomerPhone { get; set; }
        
        [MaxLength(500)]
        public string? CustomerAddress { get; set; }
        
        [Required]
        public DateTime OrderDate { get; set; }
        
        public DateTime? ExpectedDeliveryDate { get; set; }
        
        [MaxLength(20)]
        public string Status { get; set; } = "Pending";
        
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; } = 0;
        
        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountAmount { get; set; } = 0;
        
        [Column(TypeName = "decimal(18,2)")]
        public decimal TaxAmount { get; set; } = 0;
        
        [Column(TypeName = "decimal(18,2)")]
        public decimal FinalAmount { get; set; } = 0;
        
        public int CreatedBy { get; set; }
        
        [MaxLength(500)]
        public string? Notes { get; set; }
        
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        
        // Navigation properties
        public User? CreatedByUser { get; set; }
        public ICollection<SalesOrderItem>? SalesOrderItems { get; set; }
        public ICollection<Invoice>? Invoices { get; set; }
    }
}
