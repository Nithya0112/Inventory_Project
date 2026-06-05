using System.ComponentModel.DataAnnotations;

namespace ProductApi.Models
{
    public class Sale
    {
        [Key]
        public int SaleId { get; set; }

        public string CustomerName { get; set; }

        public decimal TotalAmount { get; set; }
    }
}