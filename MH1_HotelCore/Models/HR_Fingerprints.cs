using System;
using System.ComponentModel.DataAnnotations;

namespace MH1_HotelCore.Models
{
    /// <summary>
    /// جدول البصمات الخاصة بالموظفين
    /// </summary>
    public class HR_Fingerprints
    {

        [Key]
        public int FingerprintID { get; set; }
        public int EmpID { get; set; }
        public int FingerIndex { get; set; }
        public string DeviceIP { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
