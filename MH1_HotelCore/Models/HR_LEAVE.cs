using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MH1_HotelCore.Models
{
    /// <summary>
    /// جدول الإجازات HR_LEAVE
    /// </summary>
    [Table("HR_LEAVE")]
    public class HR_LEAVE
    {
        [Key]
        public int LeaveID { get; set; }                 // المفتاح الأساسي

        [Required]
        public int EmpID { get; set; }                   // رقم الموظف

        public int? DeptID { get; set; }                 // القسم
        public int? HotelID { get; set; }                // الفندق

        public DateTime? StartDate { get; set; }         // تاريخ بداية الإجازة
        public DateTime? EndDate { get; set; }           // تاريخ نهاية الإجازة

        [MaxLength(50)]
        public string? LeaveType { get; set; }           // نوع الإجازة

        public int? TotalDays { get; set; }              // عدد الأيام

        [MaxLength(20)]
        public string? Status { get; set; }              // حالة الإجازة

        [MaxLength(20)]
        public string? OrderCode { get; set; }           // كود الأمر

        public string? Remarks { get; set; }             // ملاحظات

        public DateTime? CreatedAt { get; set; }         // تاريخ الإنشاء

        // ✅ العلاقات
        public HR_EMP? Employee { get; set; }            // علاقة مع جدول الموظفين
        public Departments? Department { get; set; }     // علاقة مع جدول الأقسام
        public Hotels? Hotel { get; set; }               // علاقة مع جدول الفنادق
    }
}
