using System;
using System.ComponentModel.DataAnnotations;

namespace MH1_HotelCore.Models
{
    public class AttendanceLog
    {
        [Key]   // ✅ المفتاح الأساسي
        public int LogID { get; set; }
        public int EmpID { get; set; }
        public DateTime LogTime { get; set; }
        public string Status { get; set; } = string.Empty;
        public string DeviceIP { get; set; } = string.Empty;
    }
}
