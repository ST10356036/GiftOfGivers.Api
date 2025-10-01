
using System.ComponentModel.DataAnnotations;

namespace GiftOfGivers.Api.Models
{
    public class Role
    {
        [Key]
        public int RoleID { get; set; }
        [Required, MaxLength(50)]
        public string Name { get; set; }
    }
}
