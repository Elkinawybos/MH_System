using System;
using System.ComponentModel.DataAnnotations;

namespace MH1_HotelCore.Models
{
    public class HR_FingerprintSettings
    {

        [Key]
        public int DeviceID { get; set; }
        public string DeviceIP { get; set; } = string.Empty;
        public int Port { get; set; }
        public string Location { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
