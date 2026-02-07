using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MH1_HotelCore.Models
{
    [Table("HR_LatestLogPerEmp")]
    public class HR_LatestLogPerEmp
    {
        [Key]
        public int EmpID { get; set; }
        public string EmpCode { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public int DeptID { get; set; }
        public string? JobTitle { get; set; }
        public DateTime? LogTime { get; set; }
        public string? DeviceIP { get; set; }
        public string? Source { get; set; }
    }
}