using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MH1_HotelCore.Models
{
    /// <summary>
    /// جدول الحضور HR_ATT
    /// </summary>
    [Table("HR_ATT")]
    public class HR_ATT
    {
        [Key]
        public int AttID { get; set; }                        // المفتاح الأساسي

        [Required]
        public int EmpID { get; set; }                        // رقم الموظف

        [Required]
        public int DeptID { get; set; }                       // القسم

        public int? HotelID { get; set; }                     // الفندق

        [Required]
        public DateTime AttDate { get; set; }                 // تاريخ الحضور

        [Required]
        public TimeSpan AttTime { get; set; }                 // وقت الحضور

        [MaxLength(50)]
        public string? AttType { get; set; }                  // نوع الحضور (حضور/انصراف)

        [MaxLength(50)]
        public string? EntryMethod { get; set; }              // طريقة الدخول (بصمة/بطاقة/يدوي)

        public bool? IsAbsent { get; set; }                   // غياب
        public bool? IsLate { get; set; }                     // تأخير

        [MaxLength(50)]
        public string? ShiftCode { get; set; }                // كود الوردية

        [MaxLength(50)]
        public string? OrderCode { get; set; }                // كود الأمر

        [MaxLength(200)]
        public string? Remarks { get; set; }                  // ملاحظات

        public DateTime? CreatedAt { get; set; }              // تاريخ الإنشاء

        // ✅ العلاقات
        public HR_EMP? Employee { get; set; }                 // علاقة مع جدول الموظفين
        public Departments? Department { get; set; }          // علاقة مع جدول الأقسام
        public Hotels? Hotel { get; set; }                    // علاقة مع جدول الفنادق
    }
}
