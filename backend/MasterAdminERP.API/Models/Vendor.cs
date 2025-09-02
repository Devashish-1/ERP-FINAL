using System.ComponentModel.DataAnnotations;

namespace MasterAdminERP.API.Models
{
    public class Vendor
    {
        public int VendorId { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string VendorName { get; set; } = string.Empty;
        
        [MaxLength(100)]
        public string? ContactPerson { get; set; }
        
        [MaxLength(100)]
        [EmailAddress]
        public string? Email { get; set; }
        
        [MaxLength(20)]
        public string? Phone { get; set; }
        
        [MaxLength(500)]
        public string? Address { get; set; }
        
        [MaxLength(50)]
        public string? City { get; set; }
        
        [MaxLength(50)]
        public string? State { get; set; }
        
        [MaxLength(50)]
        public string? Country { get; set; }
        
        [MaxLength(10)]
        public string? PostalCode { get; set; }
        
        [MaxLength(50)]
        public string? TaxId { get; set; }
        
        [MaxLength(100)]
        public string? PaymentTerms { get; set; }
        
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        
        // Navigation properties
        public ICollection<PurchaseOrder>? PurchaseOrders { get; set; }
    }
}
