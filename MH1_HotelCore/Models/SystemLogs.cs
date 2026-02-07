using fwpf_users.Models;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MH1_HotelCore.Models
{
    /// <summary>
    /// جدول لتسجيل الأحداث والعمليات داخل النظام
    /// </summary>
    [Table("SystemLogs")]
    public class SystemLogs
    {
        [Key]
        public int LogID { get; set; }

        [Required]
        [MaxLength(50)]
        public string LogType { get; set; } = string.Empty;   // نوع الحدث (Info, Warning, Error)

        [Required]
        [MaxLength(200)]
        public string Message { get; set; } = string.Empty;   // نص الرسالة

        [MaxLength(200)]
        public string? Details { get; set; }                  // تفاصيل إضافية (اختياري)

        [Required]
        public DateTime Timestamp { get; set; } = DateTime.Now; // وقت تسجيل الحدث

        [Required]
        public int HotelID { get; set; }                      // ربط الحدث بالفندق

        // ✅ علاقة مع جدول الفنادق
        public Hotels? Hotel { get; set; }                     // علاقة مع جدول Hotels
    }
}
