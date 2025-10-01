
using System.ComponentModel.DataAnnotations;

namespace GiftOfGivers.Api.Models
{
    public class Location
    {
        [Key]
        public int LocationID { get; set; }
        public string AddressLine1 { get; set; }
        public string City { get; set; }
        public string Province { get; set; }
        public string Country { get; set; } = "South Africa";
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
    }
}