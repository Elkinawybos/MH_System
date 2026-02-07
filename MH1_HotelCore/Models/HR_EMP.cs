using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MH1_HotelCore.Models
{
    /// <summary>
    /// جدول الموظفين HR_EMP
    /// </summary>
    [Table("HR_EMP")]
    public class HR_EMP
    {
        [Key]
        public int EmpID { get; set; }                        // المفتاح الأساسي

        [Required, MaxLength(50)]
        public string EmpCode { get; set; } = string.Empty;   // كود الموظف

        [Required, MaxLength(100)]
        public string FullName { get; set; } = string.Empty;  // الاسم الكامل

        [MaxLength(100)]
        public string? JobTitle { get; set; }                 // الوظيفة

        [Required]
        public int DeptID { get; set; }                       // القسم
        public int? HotelID { get; set; }                     // الفندق

        public DateTime? HireDate { get; set; }
        public DateTime? BirthDate { get; set; }
        public string? NationalID { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public string? MaritalStatus { get; set; }
        public string? Religion { get; set; }
        public string? Qualification { get; set; }
        public string? QualificationType { get; set; }
        public decimal? BaseSalary { get; set; }
        public string? ContractType { get; set; }
        public string? InsuranceNumber { get; set; }
        public string? InsuranceStatus { get; set; }
        public bool? IsResident { get; set; }
        public string? FingerPrintCode { get; set; }
        public string? PhotoPath { get; set; }
        public string? EmergencyContact { get; set; }
        public string? OrderCode { get; set; }
        public string? ShiftCode { get; set; }
        public string? ShiftPattern { get; set; }
        public int? Age { get; set; }
        public string? AgeGroup { get; set; }

        // ✅ بيانات الخدمة والتأمينات
        public int? ServiceDays { get; set; }
        public int? ServiceMonths { get; set; }
        public int? ServiceYears { get; set; }
        public string? ServiceGroup { get; set; }
        public int? PreviousInsuranceDays { get; set; }
        public int? PreviousInsuranceMonths { get; set; }
        public int? PreviousInsuranceYears { get; set; }

        // ✅ بيانات الإجازات
        public decimal? LeaveAnnual_Entitled { get; set; }
        public decimal? LeaveAnnual_Remaining { get; set; }
        public decimal? LeaveAnnual_Used { get; set; }
        public decimal? LeaveCasual_Entitled { get; set; }
        public decimal? LeaveCasual_Remaining { get; set; }
        public decimal? LeaveCasual_Used { get; set; }

        // ✅ بيانات الجزاءات
        public int? SanctionCount { get; set; }
        public string? SanctionType { get; set; }

        // ✅ بيانات الإقامة
        public int? AccommodationPlaceID { get; set; }
        public string? AccommodationStatus { get; set; }
        public string? AccommodationType { get; set; }

        public DateTime? CreatedAt { get; set; }

        // ✅ علاقات Navigation Properties
        public Departments? Department { get; set; }
        public Hotels? Hotel { get; set; }
        public HR_AccommodationPlaces? AccommodationPlace { get; set; } // علاقة مع أماكن الإقامة
        public HR_ShiftTypes? ShiftType { get; set; }                   // علاقة مع أنواع الورديات
        public ICollection<HR_SAN>? Sanctions { get; set; }             // الجزاءات المرتبطة بالموظف
        public ICollection<DailyAssignments>? DailyAssignments { get; set; } // المهام اليومية
        public ICollection<MaintenanceRequests>? MaintenanceRequests { get; set; } // طلبات الصيانة
        public ICollection<GuestComplaints>? ComplaintsReported { get; set; } // الشكاوى المسجلة بواسطة الموظف
    }
}
