using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MH1_HotelCore.Models
{
    /// <summary>
    /// جدول SYS_ROL لإدارة صلاحيات النظام
    /// </summary>
    [Table("SYS_ROL")]
    public class SYS_ROL
    {
        [Key]
        public int RoleID { get; set; }   // ✅ المفتاح الأساسي

        [Required]
        [MaxLength(100)]
        public string RoleName { get; set; } = string.Empty;

        [MaxLength(200)]
        public string? Description { get; set; }

        // ✅ خليها Nullable علشان القاعدة ممكن تضبطها بـ GETDATE()
        public DateTime? CreatedAt { get; set; }

        // ✅ صلاحيات أساسية
        public bool CanManageUsers { get; set; } = false;
        public bool CanViewReports { get; set; } = false;
        public bool CanManageFinance { get; set; } = false;
        public bool CanManageHotel { get; set; } = false;

        // ✅ صلاحيات جديدة
        public bool IsGroupAdmin { get; set; } = false;       // صلاحية إدارة مجموعة فنادق
        public bool IsHotelSupervisor { get; set; } = false;  // صلاحية مشرف فندق واحد

        // ✅ علاقة مع المستخدمين
        public ICollection<SYS_USERS>? Users { get; set; }
    }
}
