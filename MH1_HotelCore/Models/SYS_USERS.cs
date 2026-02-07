using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MH1_HotelCore.Models
{
    /// <summary>
    /// جدول SYS_USERS لإدارة مستخدمي النظام
    /// </summary>
    [Table("SYS_USERS")]
    public class SYS_USERS
    {
        [Key]
        public int UserID { get; set; }   // المفتاح الأساسي

        [Required]
        [MaxLength(50)]
        [Column("Username")]              // تأكيد اسم العمود
        public string Username { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        [Column("PasswordHash")]          // تأكيد اسم العمود
        public string PasswordHash { get; set; } = string.Empty;

        [MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        public int RoleID { get; set; }

        [Required]
        public int HotelID { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public bool IsActive { get; set; } = true;

        // علاقات
        public SYS_ROL? Role { get; set; }
        public Hotels? Hotel { get; set; }
    }
}
