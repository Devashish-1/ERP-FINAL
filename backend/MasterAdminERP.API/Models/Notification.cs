using System.ComponentModel.DataAnnotations;

namespace MasterAdminERP.API.Models
{
    public class Notification
    {
        public int NotificationId { get; set; }
        
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(1000)]
        public string Message { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(20)]
        public string Type { get; set; } = string.Empty;
        
        public bool IsRead { get; set; } = false;
        
        public int? UserId { get; set; }
        
        public DateTime CreatedAt { get; set; }
        
        // Navigation properties
        public User? User { get; set; }
    }
}
