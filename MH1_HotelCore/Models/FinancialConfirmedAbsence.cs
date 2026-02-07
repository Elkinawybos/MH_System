#nullable enable
using System;
using System.ComponentModel.DataAnnotations;

namespace MH1_HotelCore.Models
{
    public class FinancialConfirmedAbsence
    {
        [Key]
        public int AbsenceID { get; set; }                  // Primary Key
        public int EmpID { get; set; }                      // الموظف
        public DateTime AbsenceDate { get; set; }           // تاريخ الغياب
        public string? Reason { get; set; }                 // سبب الغياب
        public bool IsConfirmed { get; set; }               // هل الغياب مؤكد
        public decimal? DeductionAmount { get; set; }       // الخصم المالي (اختياري)
        public int? HotelID { get; set; }                   // الفندق (اختياري)
        public string? Remarks { get; set; }                // ملاحظات
        public DateTime CreatedAt { get; set; }             // وقت الإنشاء
    }
}
