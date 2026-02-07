using System.ComponentModel.DataAnnotations;

namespace MH1_HotelCore.Models
{
    public class HR_EmployeeStatusToday
    {

        [Key]
        public int EmpID { get; set; }
        public string EmpCode { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public int DeptID { get; set; }
        public string? JobTitle { get; set; }
        public DateTime? AttDate { get; set; }
        public string? AttType { get; set; }
        public bool? IsAbsent { get; set; }
        public bool? IsLate { get; set; }
        public string? LeaveStatus { get; set; }
        public string? LeaveType { get; set; }
        public string? Result { get; set; }
        public decimal? Score { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime? LastFingerLog { get; set; }
        public DateTime? EvalMonth { get; set; }
    }
}
