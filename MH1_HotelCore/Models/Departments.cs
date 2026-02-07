using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MH1_HotelCore.Models
{
    /// <summary>
    /// جدول الأقسام داخل الفندق
    /// </summary>
    [Table("Departments")]
    public class Departments
    {
        [Key]
        public int DeptID { get; set; }

        [Required]
        [MaxLength(100)]
        public string DeptName { get; set; } = string.Empty;   // اسم القسم

        [MaxLength(50)]
        public string DeptCode { get; set; } = string.Empty;   // كود القسم

        [MaxLength(50)]
        public string DeptType { get; set; } = string.Empty;   // نوع القسم (إداري، تشغيلي...)

        [Required]
        public int HotelID { get; set; }                      // ربط القسم بالفندق

        public bool IsActive { get; set; } = true;            // حالة التفعيل

        // ✅ علاقات
        public Hotels? Hotel { get; set; }                    // علاقة مع جدول Hotels
        public ICollection<HR_EMP>? Employees { get; set; }   // الموظفين المرتبطين بالقسم
    }
}
