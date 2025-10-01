
using System.ComponentModel.DataAnnotations;

namespace GiftOfGivers.Api.Models
{
    public class Pledge
    {
        [Key]
        public int PledgeID { get; set; }
        public int DonorUserID { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "ZAR";
        public DateTime PledgeDate { get; set; } = DateTime.UtcNow;
        public DateTime? DueDate { get; set; }
        public string Status { get; set; } = "Open";
        public int? ProjectID { get; set; }
    }
}
