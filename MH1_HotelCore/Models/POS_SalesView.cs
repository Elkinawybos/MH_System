using System.ComponentModel.DataAnnotations;

namespace MH1_HotelCore.Models
{
    public class POS_SalesView
    {

        [Key]
        public int TransactionID { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal? TotalPrice { get; set; }
        public string? PaymentMethod { get; set; }
        public string? Notes { get; set; }
        public DateTime TransactionDate { get; set; }
    }
}
