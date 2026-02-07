using System;
using System.ComponentModel.DataAnnotations;

namespace MH1_HotelCore.Models
{
    public class HR_ShiftCycle
    {

        [Key]
        public int CycleID { get; set; }              // المفتاح الأساسي
        public int EmpID { get; set; }                // رقم الموظف (int, NOT NULL)
        public string? ShiftCode { get; set; }         // كود الوردية (nvarchar(20), NOT NULL)
        public DateTime StartDate { get; set; }       // بداية الدورة (date, NOT NULL)
        public DateTime EndDate { get; set; }         // نهاية الدورة (date, NOT NULL)
        public int? TotalDays { get; set; }           // عدد الأيام (int, NULL مسموح)
        public int? OffDays { get; set; }             // أيام الراحة (int, NULL مسموح)
        public string? ShiftStatus { get; set; }      // حالة الوردية (nvarchar(20), NULL مسموح)
        public DateTime CreatedAt { get; set; }       // تاريخ الإنشاء (datetime, NOT NULL)
        public DateTime? ApprovalDate { get; set; }   // تاريخ الموافقة (datetime, NULL مسموح)
        public int? ApprovedBy { get; set; }          // رقم الموظف الذي وافق (int, NULL مسموح)
        public int? ShiftClosedBy { get; set; }       // الموظف الذي أغلق الدورة (int, NULL مسموح)
        public DateTime? ShiftCloseTime { get; set; } // وقت إغلاق الدورة (datetime, NULL مسموح)
        public string? Remarks { get; set; }          // ملاحظات (nvarchar(250), NULL مسموح)
        public bool IsApproved { get; set; }          // هل الدورة معتمدة (bit, NOT NULL)
    }
}
