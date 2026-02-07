using System.ComponentModel.DataAnnotations;

namespace MH1_HotelCore.Models
{
    public class Rooms
    {
        [Key]
        public int RoomId { get; set; }
        public string RoomNumber { get; set; } = string.Empty;
        public string RoomType { get; set; } = string.Empty;
        public bool IsOccupied { get; set; }
    }
}
