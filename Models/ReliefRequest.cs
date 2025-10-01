
using System.ComponentModel.DataAnnotations;

namespace GiftOfGivers.Api.Models
{
    public class ReliefRequest
    {
        [Key]
        public int RequestID { get; set; }
        [Required, MaxLength(150)]
        public string RequesterName { get; set; }
        public string RequesterContact { get; set; }
        public int? LocationID { get; set; }
        public Location Location { get; set; }
        [Required]
        public string Description { get; set; }
        public int SeverityScore { get; set; }
        public string Status { get; set; } = "Pending";
        public int? ProjectID { get; set; }
        public int CreatedByUserID { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
