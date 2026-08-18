using System.ComponentModel.DataAnnotations;

namespace OCMS2.Models
{
    public class AuditLog
    {
        public int AuditLogId { get; set; }

        [StringLength(450)]
        public string? UserId { get; set; }

        [StringLength(150)]
        public string? UserEmail { get; set; }

        [Required]
        [StringLength(50)]
        public string Action { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string EntityName { get; set; } = string.Empty;

        [StringLength(50)]
        public string? EntityId { get; set; }

        [StringLength(500)]
        public string? Details { get; set; }

        public DateTime Timestamp { get; set; } = DateTime.Now;
    }
}