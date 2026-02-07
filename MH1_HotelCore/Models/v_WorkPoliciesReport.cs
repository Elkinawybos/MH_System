namespace MH1_HotelCore.Models
{
    public class v_WorkPoliciesReport
    {
        public int PolicyID { get; set; }
        public string? PolicyName { get; set; }
        public int? CycleDays { get; set; }
        public int? MinHoursPerDay { get; set; }
        public int? OffDays { get; set; }
        public int? TotalHours { get; set; }
        public bool? SplitHoursAllowed { get; set; }
        public int? EligibleLeaveDays { get; set; }
        public DateTime? CreatedAt { get; set; }
    }
}
