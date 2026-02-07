using System.ComponentModel.DataAnnotations;

namespace MH1_HotelCore.Models
{
    public class HR_DailyAttendanceGap
    {

        [Key]
        public int EmpID { get; set; }
        public string EmpCode { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public DateTime? AttendanceDate { get; set; }
        public string? AttType { get; set; }
        public DateTime? FingerLogTime { get; set; }
        public bool? IsAbsent { get; set; }
        public bool? IsLate { get; set; }
    }
}
