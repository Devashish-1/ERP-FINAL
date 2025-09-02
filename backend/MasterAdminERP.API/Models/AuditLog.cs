using System.ComponentModel.DataAnnotations;

namespace MasterAdminERP.API.Models
{
    public class AuditLog
    {
        public int LogId { get; set; }
        
        public int? UserId { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string Action { get; set; } = string.Empty;
        
        [MaxLength(50)]
        public string? TableName { get; set; }
        
        public int? RecordId { get; set; }
        
        public string? OldValues { get; set; }
        
        public string? NewValues { get; set; }
        
        [MaxLength(45)]
        public string? IpAddress { get; set; }
        
        [MaxLength(500)]
        public string? UserAgent { get; set; }
        
        public DateTime CreatedAt { get; set; }
        
        // Navigation properties
        public User? User { get; set; }
    }
}
