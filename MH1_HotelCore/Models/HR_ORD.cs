using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MH1_HotelCore.Models
{
    /// <summary>
    /// جدول الأوامر HR_ORD
    /// </summary>
    [Table("HR_ORD")]
    public class HR_ORD
    {
        [Key]
        public int OrderID { get; set; }                    // المفتاح الأساسي

        [Required]
        [MaxLength(20)]
        public string OrderCode { get; set; } = string.Empty; // كود الأمر

        [Required]
        public int EmpID { get; set; }                      // رقم الموظف

        public int? DeptID { get; set; }                    // القسم
        public int? HotelID { get; set; }                   // الفندق

        [Required]
        public DateTime OrderDate { get; set; }             // تاريخ الأمر

        [MaxLength(50)]
        public string? OrderType { get; set; }              // نوع الأمر

        public string? Description { get; set; }            // وصف الأمر

        [MaxLength(100)]
        public string? IssuedBy { get; set; }               // مصدر الإصدار

        [MaxLength(255)]
        public string? Remarks { get; set; }                // ملاحظات

        public DateTime? CreatedAt { get; set; }            // تاريخ الإنشاء

        // ✅ العلاقات
        public HR_EMP? Employee { get; set; }               // علاقة مع جدول الموظفين
        public Departments? Department { get; set; }        // علاقة مع جدول الأقسام
        public Hotels? Hotel { get; set; }                  // علاقة مع جدول الفنادق
    }
}
