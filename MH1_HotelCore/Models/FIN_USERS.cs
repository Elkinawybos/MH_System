using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MH1_HotelCore.Models
{
    /// <summary>
    /// جدول FIN_USERS لإدارة المستخدمين الماليين داخل النظام
    /// </summary>
    [Table("FIN_USERS")]
    public class FIN_USERS
    {
        [Key]
        public int UserID { get; set; }   // ✅ المفتاح الأساسي

        [Required]
        [MaxLength(100)]
        public string Username { get; set; } = string.Empty;

        [Required]
        [MaxLength(256)]
        public string PasswordHash { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        public int RoleID { get; set; }   // ✅ ربط بالصلاحيات (من SYS_ROL)

        [Required]
        public int HotelID { get; set; }  // ✅ ربط بالفندق

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? LastLogin { get; set; }
    }
}
