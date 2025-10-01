using System.ComponentModel.DataAnnotations;

namespace GiftOfGivers.Api.Models
{
    public class Allocation
    {
        [Key]
        public int AllocationID { get; set; }
        public int ProjectID { get; set; }
        public required string ResourceType { get; set; } // Funds, Inventory, Volunteer
        public int? DonationID { get; set; }
        public int? ItemID { get; set; }
        public int? VolunteerUserID { get; set; }
        public decimal AmountOrQty { get; set; }
        public required string Notes { get; set; }
        public DateTime DateAllocated { get; set; } = DateTime.UtcNow;
    }
}
