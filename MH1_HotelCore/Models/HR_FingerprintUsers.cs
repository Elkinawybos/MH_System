using System;
using System.ComponentModel.DataAnnotations;

namespace MH1_HotelCore.Models
{
    public class HR_FingerprintUsers
    {

        [Key]
        public int FingerUserID { get; set; } // <-- ✅ تم التحديث هنا            // المفتاح الأساسي
        public int EmpID { get; set; }              // رقم الموظف (FK → HR_EMP)
        public int FingerID { get; set; }           // رقم الإصبع
        public byte[]? TemplateData { get; set; }   // بيانات البصمة
        public bool IsActive { get; set; }          // حالة التفعيل
        public DateTime CreatedAt { get; set; }     // تاريخ الإنشاء
        public DateTime UpdatedAt { get; set; }     // تاريخ التحديث
    }
}
   