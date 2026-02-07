using System;
using System.ComponentModel.DataAnnotations;

namespace MH1_HotelCore.Models
{
    public class HR_ShiftTypes
    {

        [Key]
        public string? ShiftCode { get; set; }        // كود الوردية (nvarchar(20), NOT NULL)
        public string? ShiftName { get; set; }        // اسم الوردية (nvarchar(100), NOT NULL)
        public string? Description { get; set; }     // وصف إضافي (nvarchar(250), NULL مسموح)
        public bool IsActive { get; set; }           // هل الوردية مفعلة (bit, NOT NULL)
        public DateTime CreatedAt { get; set; }      // تاريخ الإنشاء (datetime, NOT NULL)
    }
}
