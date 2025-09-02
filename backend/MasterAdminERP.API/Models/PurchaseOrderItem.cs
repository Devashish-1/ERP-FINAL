using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MasterAdminERP.API.Models
{
    public class PurchaseOrderItem
    {
        public int POItemId { get; set; }
        
        public int PurchaseOrderId { get; set; }
        
        public int ProductId { get; set; }
        
        public int Quantity { get; set; }
        
        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }
        
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPrice { get; set; }
        
        public int DeliveredQuantity { get; set; } = 0;
        
        public DateTime CreatedAt { get; set; }
        
        // Navigation properties
        public PurchaseOrder? PurchaseOrder { get; set; }
        public Product? Product { get; set; }
    }
}
