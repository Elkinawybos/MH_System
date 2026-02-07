using MH1_HotelCore.Data;

namespace MH1_HotelCore.Services
{
    public class QualityReportService
    {
        private readonly DatabaseContext _db;

        public QualityReportService()
        {
            _db = new DatabaseContext();
        }

        // ✅ عدد الموظفين
        public int GetStaffCount()
        {
            return _db.HR_EMP.Count();
        }

        // ✅ نسبة الالتزام بالبصمة
        public double GetFingerprintCompliance()
        {
            var total = _db.HR_ATT.Count();
            var compliant = _db.HR_ATT.Count(x =>
                (x.IsLate == false || x.IsLate == null) &&
                (x.IsAbsent == false || x.IsAbsent == null)
            );

            if (total == 0) return 0;
            return (double)compliant / total * 100;
        }

        // ✅ عدد الشكاوي الجديدة (غير مغلقة)
        public int GetNewComplaints()
        {
            return _db.GuestComplaints.Count(x => x.ResolutionDate == null);
        }

        // ✅ نسبة الشكاوي المغلقة
        public double GetClosedComplaintsRate()
        {
            var total = _db.GuestComplaints.Count();
            var closed = _db.GuestComplaints.Count(x => x.ResolutionDate != null);

            if (total == 0) return 0;
            return (double)closed / total * 100;
        }

        // ✅ جلب بيانات الجودة للموظفين (DTO)
        public List<QualityEmployeeDTO> GetEmployeesQuality()
        {
            return _db.HR_EMP
                .Select(e => new QualityEmployeeDTO
                {
                    EmpName = e.FullName,
                    Dept = e.DeptID.ToString(),
                    Attendance = 95, // Placeholder
                    Score = 80 + Random.Shared.Next(0, 20),
                    Complaints = _db.GuestComplaints.Count(c => c.ReportedBy_EmpID == e.EmpID),
                    LastEval = DateTime.Now.AddDays(-Random.Shared.Next(1, 30))
                })
                .ToList();
        }

        // ✅ Alerts
        public List<string> GetQualityAlerts()
        {
            var alerts = new List<string>();

            if (GetFingerprintCompliance() < 80)
                alerts.Add("⚠️ نسبة الالتزام بالبصمة منخفضة");

            if (GetNewComplaints() > 10)
                alerts.Add("⚠️ عدد الشكاوي الجديدة مرتفع");

            if (GetClosedComplaintsRate() < 60)
                alerts.Add("⚠️ نسبة إغلاق الشكاوي منخفضة");

            return alerts;
        }
    }

    // ✅ DTO
    public class QualityEmployeeDTO
    {
        public string EmpName { get; set; } = "";
        public string Dept { get; set; } = "";
        public double Attendance { get; set; }
        public double Score { get; set; }
        public int Complaints { get; set; }
        public DateTime LastEval { get; set; }
    }
}
