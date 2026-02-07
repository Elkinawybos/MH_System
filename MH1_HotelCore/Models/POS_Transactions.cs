using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("POS_Transactions")]
public class POS_Transactions
{
    [Key]
    public int TransactionID { get; set; }
    public int ItemID { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }
    [MaxLength(100)]
    public string PaymentMethod { get; set; } = string.Empty;
    [MaxLength(400)]
    public string? Notes { get; set; }
    public DateTime TransactionDate { get; set; }
    public int HotelID { get; set; }
}
