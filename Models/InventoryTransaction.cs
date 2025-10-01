
using System.ComponentModel.DataAnnotations;

namespace GiftOfGivers.Api.Models
{
    public class InventoryTransaction
    {
        [Key]
        public int TransactionID { get; set; }
        public int ItemID { get; set; }
        public int? ProjectID { get; set; }
        public string Type { get; set; } // "IN" or "OUT"
        public decimal Quantity { get; set; }
        public string Unit { get; set; }
        public DateTime TxnDate { get; set; } = DateTime.UtcNow;
        public string Reference { get; set; }
    }
}
