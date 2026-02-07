using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MH1_HotelCore.Models
{
    /// <summary>
    /// جدول سجلات البصمة HR_FingerprintLogs
    /// </summary>
    [Table("HR_FingerprintLogs")]
    public class HR_FingerprintLogs
    {
        [Key]
        public int LogID { get; set; }

        [Required]
        public int EmpId { get; set; }                        // ربط السجل بالموظف

        [Required]
        [MaxLength(50)]
        public string FingerprintCode { get; set; } = string.Empty; // كود البصمة

        [Required]
        [MaxLength(50)]
        public string DeviceIP { get; set; } = string.Empty;  // عنوان الجهاز

        [Required]
        public DateTime Timestamp { get; set; } = DateTime.Now; // وقت تسجيل البصمة

        [MaxLength(200)]
        public string? Remarks { get; set; }                  // ملاحظات إضافية (اختياري)

        // ✅ العلاقات
        public HR_EMP? Employee { get; set; }                 // علاقة مع جدول الموظفين
        public Hotels? Hotel { get; set; }                    // علاقة مع جدول الفنادق (اختياري)
    }
}
