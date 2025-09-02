using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MasterAdminERP.API.Models
{
    public class Invoice
    {
        public int InvoiceId { get; set; }
        
        [Required]
        [MaxLength(50)]
        public string InvoiceNumber { get; set; } = string.Empty;
        
        public int? SalesOrderId { get; set; }
        
        [Required]
        [MaxLength(200)]
        public string CustomerName { get; set; } = string.Empty;
        
        [MaxLength(500)]
        public string? CustomerAddress { get; set; }
        
        [Required]
        public DateTime InvoiceDate { get; set; }
        
        public DateTime? DueDate { get; set; }
        
        [Column(TypeName = "decimal(18,2)")]
        public decimal SubTotal { get; set; }
        
        [Column(TypeName = "decimal(18,2)")]
        public decimal TaxAmount { get; set; } = 0;
        
        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountAmount { get; set; } = 0;
        
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }
        
        [MaxLength(20)]
        public string Status { get; set; } = "Pending";
        
        public int CreatedBy { get; set; }
        
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        
        // Navigation properties
        public SalesOrder? SalesOrder { get; set; }
        public User? CreatedByUser { get; set; }
        public ICollection<Payment>? Payments { get; set; }
    }
}
