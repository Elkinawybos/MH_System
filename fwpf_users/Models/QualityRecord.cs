namespace fwpf_users.Models
{
    public class QualityRecord
    {
        public string EmployeeName { get; set; } = "";
        public string Department { get; set; } = "";
        public double AttendanceRate { get; set; }
        public double EvaluationScore { get; set; }
        public int ComplaintsCount { get; set; }
        public DateTime LastEvaluationDate { get; set; }
    }
}
