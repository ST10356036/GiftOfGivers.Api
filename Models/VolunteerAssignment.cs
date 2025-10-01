
using System.ComponentModel.DataAnnotations;

namespace GiftOfGivers.Api.Models
{
    public class VolunteerAssignment
    {
        [Key]
        public int AssignmentID { get; set; }
        public int ProjectID { get; set; }
        public int VolunteerUserID { get; set; }
        public string Role { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string Status { get; set; } = "Assigned";
    }
}
