namespace MH1_HotelCore.Models
{
    public class v_ShiftSummary
    {
        public int EmpID { get; set; }
        public string ShiftCode { get; set; } = string.Empty;
        public string ShiftName { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int TotalDays { get; set; }
        public int ActualHours { get; set; }
        public int TotalCycleHours { get; set; }
        public string? Description { get; set; }
        public string EligibilityStatus { get; set; } = string.Empty;
        public int CycleID { get; set; }
    }
}
