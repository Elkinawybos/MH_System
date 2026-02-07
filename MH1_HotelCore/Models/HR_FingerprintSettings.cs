using System;
using System.ComponentModel.DataAnnotations;

namespace MH1_HotelCore.Models
{
    public class HR_FingerprintSettings
    {

        [Key]
        public int SettingID { get; set; }          // المفتاح الأساسي
        public string DeviceIP { get; set; } = "";  // عنوان الجهاز
        public string? DeviceName { get; set; }     // اسم الجهاز (اختياري)
        public int DevicePort { get; set; }         // رقم المنفذ
        public int? HotelID { get; set; }           // الفندق المرتبط بالجهاز
        public DateTime LastUpdated { get; set; }   // آخر تحديث
    }
}
