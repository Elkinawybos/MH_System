using System;
using System.ComponentModel.DataAnnotations;

namespace MH1_HotelCore.Models
{
    public class HR_FingerprintBinding
    {

        [Key]
        public int BindingID { get; set; }                   // المفتاح الأساسي
        public int? EmpID { get; set; }                      // رقم الموظف (int, NULL مسموح)
        public string? DeviceID { get; set; }                // معرف الجهاز (nvarchar(100), NULL مسموح)
        public byte[]? FingerprintTemplate { get; set; }     // قالب البصمة (varbinary, NULL مسموح)
        public DateTime? BoundAt { get; set; }               // وقت الربط (datetime, NULL مسموح)
    }
}
