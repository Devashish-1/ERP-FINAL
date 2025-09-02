using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MasterAdminERP.API.Models
{
    public class Payment
    {
        public int PaymentId { get; set; }
        
        [Required]
        [MaxLength(50)]
        public string PaymentNumber { get; set; } = string.Empty;
        
        public int? InvoiceId { get; set; }
        
        [Required]
        [MaxLength(20)]
        public string PaymentType { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(20)]
        public string PaymentMethod { get; set; } = string.Empty;
        
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }
        
        [Required]
        public DateTime PaymentDate { get; set; }
        
        [MaxLength(100)]
        public string? ReferenceNumber { get; set; }
        
        [MaxLength(500)]
        public string? Notes { get; set; }
        
        public int CreatedBy { get; set; }
        
        public DateTime CreatedAt { get; set; }
        
        // Navigation properties
        public Invoice? Invoice { get; set; }
        public User? CreatedByUser { get; set; }
    }
}
