namespace MH1_HotelCore.Models
{
    public class v_AttendanceSummary
    {
        public int EmpID { get; set; }
        public int? CountedDays { get; set; }
        public int? EligibleLeaveDays { get; set; }
        public int? ExcludedDays { get; set; }
        public int? RealAbsenceDays { get; set; }
        public int? TotalHours { get; set; }
    }
}
