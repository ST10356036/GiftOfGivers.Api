
using System.ComponentModel.DataAnnotations;

namespace GiftOfGivers.Api.Models
{
    public class Donation
    {
        [Key]
        public int DonationID { get; set; }
        public int DonorUserID { get; set; }
        public User Donor { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "ZAR";
        public string Method { get; set; }
        public string Reference { get; set; }
        public int? ProjectID { get; set; }
        public DateTime DateReceived { get; set; } = DateTime.UtcNow;
    }
}