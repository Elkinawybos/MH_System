using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MH1_HotelCore.Models
{
    /// <summary>
    /// جدول شكاوى الضيوف GuestComplaints
    /// </summary>
    [Table("GuestComplaints")]
    public class GuestComplaints
    {
        [Key]
        public int ComplaintID { get; set; }                      // المفتاح الأساسي

        [Required, MaxLength(500)]
        public string ComplaintDescription { get; set; } = string.Empty; // وصف الشكوى

        public DateTime? ComplaintDate { get; set; }              // تاريخ الشكوى

        [MaxLength(100)]
        public string ComplaintType { get; set; } = string.Empty; // نوع الشكوى

        public string? ResolutionStatus { get; set; }             // حالة الحل
        public DateTime? ResolutionDate { get; set; }             // تاريخ الحل

        [Required]
        public int HotelID { get; set; }                          // الفندق المرتبط بالشكوى

        public int? AssignedTo_DeptID { get; set; }               // القسم المسؤول
        public int? ReportedBy_EmpID { get; set; }                // الموظف الذي سجل الشكوى
        public int? RoomID { get; set; }                          // رقم الغرفة (ID)
        public string? RoomNumber { get; set; }                   // رقم الغرفة نصيًا
        public string? GuestName { get; set; }                    // اسم الضيف
        public string? RootCauseAnalysis { get; set; }            // تحليل السبب الجذري
        public DateTime? CreatedAt { get; set; }                  // وقت الإنشاء

        // ✅ علاقات Navigation Properties
        public Hotels? Hotel { get; set; }                        // علاقة مع جدول Hotels
        public Departments? Department { get; set; }              // علاقة مع جدول Departments
        public HR_EMP? ReportedByEmployee { get; set; }           // علاقة مع جدول HR_EMP
    }
}
