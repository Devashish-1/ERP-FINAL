using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MasterAdminERP.API.Models
{
    public class Inventory
    {
        public int InventoryId { get; set; }
        
        public int ProductId { get; set; }
        
        [MaxLength(50)]
        public string? BatchNumber { get; set; }
        
        [MaxLength(50)]
        public string? LotNumber { get; set; }
        
        public int QuantityAvailable { get; set; } = 0;
        public int QuantityReserved { get; set; } = 0;
        public int QuantityPending { get; set; } = 0;
        public DateTime? ExpiryDate { get; set; }
        
        [MaxLength(100)]
        public string? Location { get; set; }
        
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        
        // Navigation properties
        public Product? Product { get; set; }
    }
}
