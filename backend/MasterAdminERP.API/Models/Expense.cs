using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MasterAdminERP.API.Models
{
    public class Expense
    {
        public int ExpenseId { get; set; }
        
        [Required]
        [MaxLength(50)]
        public string ExpenseNumber { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(50)]
        public string ExpenseType { get; set; } = string.Empty;
        
        [MaxLength(500)]
        public string? Description { get; set; }
        
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }
        
        [Required]
        public DateTime ExpenseDate { get; set; }
        
        public int? VendorId { get; set; }
        
        [MaxLength(20)]
        public string? PaymentMethod { get; set; }
        
        [MaxLength(100)]
        public string? ReferenceNumber { get; set; }
        
        public int CreatedBy { get; set; }
        
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        
        // Navigation properties
        public Vendor? Vendor { get; set; }
        public User? CreatedByUser { get; set; }
    }
}
