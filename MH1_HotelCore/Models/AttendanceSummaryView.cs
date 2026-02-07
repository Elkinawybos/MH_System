using System;
using System.ComponentModel.DataAnnotations;

namespace MH1_HotelCore.Models
{
    /// <summary>
    /// ملخص الحضور والانصراف للموظف
    /// </summary>
    public class HR_AttendanceSummary
    {
        [Key]
        public int SummaryID { get; set; }       // ✅ الخاصية الناقصة اتضافت
        public int EmpID { get; set; }
        public DateTime AttDate { get; set; }
        public int TotalHours { get; set; }
        public int LateMinutes { get; set; }
        public int EarlyLeaveMinutes { get; set; }
        public bool IsAbsent { get; set; }
        public string? Remarks { get; set; }     // Nullable لتفادي التحذيرات
    }
}
