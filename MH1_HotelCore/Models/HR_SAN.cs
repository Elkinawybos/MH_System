using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MH1_HotelCore.Models
{
    /// <summary>
    /// جدول الجزاءات HR_SAN
    /// </summary>
    [Table("HR_SAN")]
    public class HR_SAN
    {
        [Key]
        public int SanctionID { get; set; }                 // المفتاح الأساسي

        [Required]
        public int EmpID { get; set; }                      // رقم الموظف

        public int? DeptID { get; set; }                    // القسم
        public int? HotelID { get; set; }                   // الفندق

        public DateTime? SanctionDate { get; set; }         // تاريخ الجزاء

        [MaxLength(50)]
        public string? SanctionType { get; set; }           // نوع الجزاء

        public string? Reason { get; set; }                 // السبب

        [MaxLength(255)]
        public string? Remarks { get; set; }                // ملاحظات

        public int? HR_Review_EmpID { get; set; }           // الموظف المراجع
        public string? HR_Review_Notes { get; set; }        // ملاحظات المراجعة

        public bool? IsConfirmedByGM { get; set; }          // تأكيد المدير العام

        [MaxLength(20)]
        public string? OrderCode { get; set; }              // كود الأمر

        public DateTime? CreatedAt { get; set; }            // تاريخ الإنشاء

        // ✅ العلاقات
        public HR_EMP? Employee { get; set; }               // علاقة مع جدول الموظفين
        public Departments? Department { get; set; }        // علاقة مع جدول الأقسام
        public Hotels? Hotel { get; set; }                  // علاقة مع جدول الفنادق
        public HR_ORD? Order { get; set; }                  // علاقة مع جدول الأوامر
    }
}
