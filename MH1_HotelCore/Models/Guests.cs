using System.ComponentModel.DataAnnotations;

namespace MH1_HotelCore.Models
{
    public class Guests
    {

        [Key]
        public int GuestID { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string? NationalID { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public DateTime? CreatedAt { get; set; }
    }
}
