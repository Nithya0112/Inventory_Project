using System.ComponentModel.DataAnnotations;

namespace ProductApi.Models
{
    public class InventoryRecord
    {
        [Key]
        public int InventoryId { get; set; }

        public int Quantity { get; set; }

        public string Status { get; set; }
    }
}