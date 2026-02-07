namespace MH1_HotelCore.Models
{
    public class v_Employee_Dashboard
    {
        public int EmpID { get; set; }
        public string EmpCode { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public int DeptID { get; set; }
        public string? DeptName { get; set; }
        public string? JobTitle { get; set; }
        public int AttendanceLast30Days { get; set; }
        public int LateCountLast30Days { get; set; }
        public string CurrentStatus { get; set; } = string.Empty;
        public string PerformanceStatus { get; set; } = string.Empty;
        public decimal RemainingLeaveBalance { get; set; }
    }
}
