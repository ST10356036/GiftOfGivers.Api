
using System.ComponentModel.DataAnnotations;

namespace GiftOfGivers.Api.Models
{
    public class VolunteerProfile
    {
        [Key]
        public int UserID { get; set; }
        public string Skills { get; set; }
        public string Certifications { get; set; }
        public string Languages { get; set; }
        public int? HomeLocationID { get; set; }
        public string Availability { get; set; }
        public bool Verified { get; set; } = false;
    }
}
