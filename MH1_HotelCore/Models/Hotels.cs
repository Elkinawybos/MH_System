using DocumentFormat.OpenXml.Wordprocessing;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MH1_HotelCore.Models
{
    /// <summary>
    /// جدول الفنادق داخل النظام
    /// </summary>
    [Table("Hotels")]
    public class Hotels
    {
        [Key]
        public int HotelID { get; set; }

        [Required, MaxLength(200)]
        public string HotelName { get; set; } = string.Empty;   // اسم الفندق

        [MaxLength(200)]
        public string Location { get; set; } = string.Empty;    // موقع الفندق

        public bool IsActive { get; set; } = true;              // حالة التفعيل

        // ✅ علاقات أساسية
        public ICollection<SYS_USERS>? Users { get; set; }
        public ICollection<SystemLogs>? Logs { get; set; }
        public ICollection<GuestComplaints>? Complaints { get; set; }

        // ✅ علاقات إضافية حسب الـ FKs
        public ICollection<HR_EMP>? Employees { get; set; }             // الموظفين المرتبطين بالفندق
        public ICollection<HR_ATT>? Attendances { get; set; }           // سجلات الحضور
        public ICollection<HR_SAN>? Sanctions { get; set; }             // الجزاءات المرتبطة بالفندق
        public ICollection<DailyAssignments>? DailyAssignments { get; set; } // المهام اليومية
        public ICollection<MaintenanceRequests>? MaintenanceRequests { get; set; } // طلبات الصيانة
        public ICollection<POS_Transactions>? Transactions { get; set; } // معاملات نقاط البيع
        public ICollection<Rooms>? Rooms { get; set; }                   // الغرف المرتبطة بالفندق
    }
}
