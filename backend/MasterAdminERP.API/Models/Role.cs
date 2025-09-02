using System.ComponentModel.DataAnnotations;

namespace MasterAdminERP.API.Models
{
    public class Role
    {
        public int RoleId { get; set; }
        
        [Required]
        [MaxLength(50)]
        public string RoleName { get; set; } = string.Empty;
        
        [MaxLength(255)]
        public string? Description { get; set; }
        
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
