using System.ComponentModel.DataAnnotations;

namespace MH1_HotelCore.Models
{
    public class HR_EmployeeOverview
    {

        [Key]
        public int EmpID { get; set; }
        public string EmpCode { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public int DeptID { get; set; }
        public string? JobTitle { get; set; }
        public string? AccommodationStatus { get; set; }
        public string? AccommodationType { get; set; }
        public string? ShiftPattern { get; set; }
    }
}
