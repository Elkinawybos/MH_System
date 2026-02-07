using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MH1_HotelCore.Models
{
    /// <summary>
    /// جدول الرواتب HR_PAYROLL
    /// </summary>
    [Table("HR_PAYROLL")]
    public class HR_PAYROLL
    {
        [Key]
        public int PayrollID { get; set; }                 // المفتاح الأساسي

        [Required]
        public int EmpID { get; set; }                     // رقم الموظف

        public int? DeptID { get; set; }                   // القسم

        [Required]
        public decimal BaseSalary { get; set; }            // الراتب الأساسي

        public decimal? NetSalary { get; set; }            // صافي الراتب
        public decimal? DeductionAbsence { get; set; }     // خصومات الغياب
        public decimal? DeductionSanction { get; set; }    // خصومات الجزاءات

        [Required]
        public DateTime PayrollMonth { get; set; }         // شهر الرواتب

        public DateTime? ClosureDate { get; set; }         // تاريخ الإغلاق

        [MaxLength(20)]
        public string? Status { get; set; }                // حالة الرواتب

        [MaxLength(255)]
        public string? Remarks { get; set; }               // ملاحظات

        public DateTime? CreatedAt { get; set; }           // تاريخ الإنشاء

        // ✅ العلاقات
        public HR_EMP? Employee { get; set; }              // علاقة مع جدول الموظفين
        public Departments? Department { get; set; }       // علاقة مع جدول الأقسام
        public Hotels? Hotel { get; set; }                 // علاقة مع جدول الفنادق
    }
}
