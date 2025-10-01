
using System.ComponentModel.DataAnnotations;

namespace GiftOfGivers.Api.Models
{
    public class InventoryItem
    {
        [Key]
        public int ItemID { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public string Unit { get; set; }
        public decimal? ReorderLevel { get; set; }
    }
}
