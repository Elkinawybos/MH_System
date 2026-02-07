namespace fwpf_users.Models
{
    public class QualityDashboardRecord
    {
        public string Department { get; set; } = string.Empty;
        public double QualityScore { get; set; }
        public double AttendanceRate { get; set; }
        public int Complaints { get; set; }
    }
}
