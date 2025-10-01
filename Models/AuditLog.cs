using System.ComponentModel.DataAnnotations;

namespace GiftOfGivers.Api.Models
{
    public class AuditLog
    {
        [Key]
        public long AuditID { get; set; }
        public int? UserID { get; set; }
        public string? Entity { get; set; }
        public int? EntityID { get; set; }
        public string Action { get; set; }
        public string Details { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
