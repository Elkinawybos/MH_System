using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MH1_HotelCore.Models
{
    /// <summary>
    /// جدول تقييم الأداء HR_PERFORMANCE
    /// </summary>
    [Table("HR_PERFORMANCE")]
    public class HR_PERFORMANCE
    {
        [Key]
        public int PerformanceID { get; set; }               // المفتاح الأساسي

        [Required]
        public int EmpID { get; set; }                       // الموظف المرتبط بالتقييم

        public int? DeptID { get; set; }                     // القسم
        public int? HotelID { get; set; }                    // الفندق

        [Required]
        public DateTime EvaluationDate { get; set; }         // تاريخ التقييم

        [MaxLength(100)]
        public string? EvaluationType { get; set; }          // نوع التقييم (سنوي/شهري/ربع سنوي)

        [Range(0, 100)]
        public int Score { get; set; }                       // درجة التقييم (0-100)

        [MaxLength(255)]
        public string? EvaluatorName { get; set; }           // اسم المقيم

        public string? Strengths { get; set; }               // نقاط القوة
        public string? Weaknesses { get; set; }              // نقاط الضعف
        public string? Recommendations { get; set; }         // التوصيات

        [MaxLength(20)]
        public string? Status { get; set; }                  // حالة التقييم (معتمد/معلق)

        public DateTime? CreatedAt { get; set; }             // تاريخ الإنشاء

        // ✅ العلاقات
        public HR_EMP? Employee { get; set; }                // علاقة مع جدول الموظفين
        public Departments? Department { get; set; }         // علاقة مع جدول الأقسام
        public Hotels? Hotel { get; set; }                   // علاقة مع جدول الفنادق
    }
}
