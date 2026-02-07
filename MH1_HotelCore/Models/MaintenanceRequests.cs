using System.ComponentModel.DataAnnotations;

namespace MH1_HotelCore.Models
{
    public class MaintenanceRequests
    {
        [Key]
        public int RequestId { get; set; }
        public string RoomNumber { get; set; } = string.Empty;
        public string IssueDescription { get; set; } = string.Empty;
        public DateTime RequestDate { get; set; }
        public string Status { get; set; } = "Pending";
    }
}
