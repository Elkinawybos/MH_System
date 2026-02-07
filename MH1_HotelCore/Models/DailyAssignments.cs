using System.ComponentModel.DataAnnotations;

namespace MH1_HotelCore.Models
{
    public class DailyAssignments
    {
        [Key]
        public int AssignmentId { get; set; }
        public int EmployeeId { get; set; }
        public string TaskDescription { get; set; } = string.Empty;
        public DateTime AssignedDate { get; set; }
    }
}
