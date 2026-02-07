using System;
using System.ComponentModel.DataAnnotations;

namespace MH1_HotelCore.Models
{
    /// <summary>
    /// View من القاعدة لعرض الغياب المؤكد
    /// </summary>
    public class ConfirmedAbsenceView
    {
        [Key]
        public int EmpID { get; set; }
        public DateTime AbsenceDate { get; set; }
        public string? Reason { get; set; }   // Nullable علشان نتجنب خطأ الـ Non-nullable
        public bool IsFinanciallyConfirmed { get; set; }
    }
}
