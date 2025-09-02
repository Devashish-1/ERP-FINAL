using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MasterAdminERP.API.Models
{
    public class PurchaseOrder
    {
        public int PurchaseOrderId { get; set; }
        
        [Required]
        [MaxLength(50)]
        public string PONumber { get; set; } = string.Empty;
        
        public int VendorId { get; set; }
        
        [Required]
        public DateTime OrderDate { get; set; }
        
        public DateTime? ExpectedDeliveryDate { get; set; }
        
        [MaxLength(20)]
        public string Status { get; set; } = "Pending";
        
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; } = 0;
        
        public int CreatedBy { get; set; }
        public int? ApprovedBy { get; set; }
        public DateTime? ApprovedAt { get; set; }
        
        [MaxLength(500)]
        public string? Notes { get; set; }
        
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        
        // Navigation properties
        public Vendor? Vendor { get; set; }
        public User? CreatedByUser { get; set; }
        public User? ApprovedByUser { get; set; }
        public ICollection<PurchaseOrderItem>? PurchaseOrderItems { get; set; }
    }
}
