using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MH1_HotelCore.Models
{
    /// <summary>
    /// جدول التدريب HR_TRAINING
    /// </summary>
    [Table("HR_TRAINING")]
    public class HR_TRAINING
    {
        [Key]
        public int TrainingID { get; set; }                  // المفتاح الأساسي

        [Required]
        public int EmpID { get; set; }                       // الموظف المستهدف بالتدريب

        public int? DeptID { get; set; }                     // القسم المرتبط بالتدريب
        public int? HotelID { get; set; }                    // الفندق المرتبط بالتدريب

        [Required]
        [MaxLength(200)]
        public string TrainingTitle { get; set; } = string.Empty; // عنوان الدورة التدريبية

        [MaxLength(100)]
        public string? TrainingType { get; set; }            // نوع التدريب (داخلي/خارجي/أونلاين)

        public DateTime? StartDate { get; set; }             // تاريخ بداية التدريب
        public DateTime? EndDate { get; set; }               // تاريخ نهاية التدريب

        [MaxLength(100)]
        public string? TrainerName { get; set; }             // اسم المدرب

        [MaxLength(255)]
        public string? Location { get; set; }                // مكان التدريب

        public int? DurationDays { get; set; }               // مدة التدريب بالأيام

        [MaxLength(20)]
        public string? Status { get; set; }                  // حالة التدريب (مكتمل/معلق/ملغي)

        public string? Remarks { get; set; }                 // ملاحظات إضافية

        public DateTime? CreatedAt { get; set; }             // تاريخ الإنشاء

        // ✅ العلاقات
        public HR_EMP? Employee { get; set; }                // علاقة مع جدول الموظفين
        public Departments? Department { get; set; }         // علاقة مع جدول الأقسام
        public Hotels? Hotel { get; set; }                   // علاقة مع جدول الفنادق
    }
}
