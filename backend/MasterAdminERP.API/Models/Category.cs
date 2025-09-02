using System.ComponentModel.DataAnnotations;

namespace MasterAdminERP.API.Models
{
    public class Category
    {
        public int CategoryId { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string CategoryName { get; set; } = string.Empty;
        
        [MaxLength(255)]
        public string? Description { get; set; }
        
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        
        // Navigation properties
        public ICollection<Product>? Products { get; set; }
    }
}
