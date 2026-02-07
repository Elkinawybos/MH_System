using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using MH1_HotelCore.Data;
using MH1_HotelCore.Models;
using Microsoft.EntityFrameworkCore;

namespace fwpf_users.ViewModels
{
    public class FingerprintLogsViewModel
    {
        private readonly DatabaseContext _db = new();

        // ✅ الفلاتر
        public ObservableCollection<string> SearchLevels { get; set; } =
            new() { "موظف", "قسم", "فندق", "كل الموظفين" };

        public string SelectedSearchLevel { get; set; } = "موظف";

        public ObservableCollection<object> EntityList { get; set; } = new();
        public object? SelectedEntity { get; set; }

        public ObservableCollection<HR_FingerprintDevices> Devices { get; set; } = new();
        public HR_FingerprintDevices? SelectedDevice { get; set; }

        public ObservableCollection<string> QueryTypes { get; set; } =
            new() { "آخر بصمة", "آخر 24 ساعة", "ملخص الأيام (IN/OUT)" };

        public string SelectedQueryType { get; set; } = "آخر بصمة";

        public DateTime FromDate { get; set; } = DateTime.Today;
        public DateTime ToDate { get; set; } = DateTime.Today;

        public string FromTime { get; set; } = "00:00";
        public string ToTime { get; set; } = "23:59";

        // ✅ النتائج
        public ObservableCollection<object> Results { get; set; } = new();

        public FingerprintLogsViewModel()
        {
            LoadDevices();
            LoadEntities();
        }

        private void LoadDevices()
        {
            Devices.Clear();
            foreach (var d in _db.HR_FingerprintDevices.AsNoTracking())
                Devices.Add(d);
        }

        private void LoadEntities()
        {
            EntityList.Clear();

            if (SelectedSearchLevel == "موظف")
            {
                foreach (var emp in _db.HR_EMP.AsNoTracking())
                    EntityList.Add(emp);
            }
            else if (SelectedSearchLevel == "قسم")
            {
                foreach (var dept in _db.Departments.AsNoTracking())
                    EntityList.Add(dept);
            }
            else if (SelectedSearchLevel == "فندق")
            {
                foreach (var h in _db.Hotels.AsNoTracking())
                    EntityList.Add(h);
            }
        }

        // ✅ تنفيذ البحث
        public async Task ExecuteSearchAsync()
        {
            Results.Clear();

            if (SelectedQueryType == "آخر بصمة")
                await LoadLatestLogAsync();

            else if (SelectedQueryType == "آخر 24 ساعة")
                await LoadLast24HoursAsync();

            else if (SelectedQueryType == "ملخص الأيام (IN/OUT)")
                await LoadDailySummaryAsync();
        }

        // ✅ 1) آخر بصمة
        private async Task LoadLatestLogAsync()
        {
            var query = _db.HR_LatestLogPerEmp.AsNoTracking().AsQueryable();

            if (SelectedSearchLevel == "موظف" && SelectedEntity is HR_EMP emp)
                query = query.Where(x => x.EmpID == emp.EmpID);

            if (SelectedSearchLevel == "قسم" && SelectedEntity is Departments dept)
                query = query.Where(x => x.DeptID == dept.DeptID);

            // ✅ مفيش HotelID في HR_LatestLogPerEmp → اتشالت

            foreach (var row in await query.ToListAsync())
                Results.Add(row);
        }

        // ✅ 2) آخر 24 ساعة
        private async Task LoadLast24HoursAsync()
        {
            DateTime from = DateTime.Now.AddHours(-24);

            var query = _db.HR_FingerprintLogs
                .Where(x => x.Timestamp >= from)
                .AsNoTracking()
                .AsQueryable();

            if (SelectedSearchLevel == "موظف" && SelectedEntity is HR_EMP emp)
                query = query.Where(x => x.EmpId == emp.EmpID);

            if (SelectedDevice is not null)
                query = query.Where(x => x.DeviceIP == SelectedDevice.DeviceIP);

            foreach (var row in await query.OrderBy(x => x.Timestamp).ToListAsync())
                Results.Add(row);
        }

        // ✅ 3) ملخص الأيام (IN/OUT)
        private async Task LoadDailySummaryAsync()
        {
            DateTime from = FromDate.Date;
            DateTime to = ToDate.Date;

            var employees = _db.HR_EMP.AsQueryable();

            if (SelectedSearchLevel == "موظف" && SelectedEntity is HR_EMP selectedEmp)
                employees = employees.Where(x => x.EmpID == selectedEmp.EmpID);

            if (SelectedSearchLevel == "قسم" && SelectedEntity is Departments dept)
                employees = employees.Where(x => x.DeptID == dept.DeptID);

            if (SelectedSearchLevel == "فندق" && SelectedEntity is Hotels hotel)
                employees = employees.Where(x => x.HotelID == hotel.HotelID);

            foreach (var emp in await employees.ToListAsync())
            {
                for (var day = from; day <= to; day = day.AddDays(1))
                {
                    var logs = await _db.HR_FingerprintLogs
                        .Where(x => x.EmpId == emp.EmpID && x.Timestamp.Date == day)
                        .OrderBy(x => x.Timestamp)
                        .ToListAsync();

                    var result = AttendanceEngine.CalculateDay(emp, day, logs);
                    Results.Add(result);
                }
            }
        }
    }

    // ✅ Attendance Engine
    public static class AttendanceEngine
    {
        public static DailyAttendanceResult CalculateDay(HR_EMP emp, DateTime date, List<HR_FingerprintLogs> logs)
        {
            if (logs.Count == 0)
            {
                return new DailyAttendanceResult
                {
                    EmpID = emp.EmpID,
                    FullName = emp.FullName,
                    Date = date,
                    Status = "غياب",
                    Hours = 0
                };
            }

            var first = logs.First().Timestamp;
            var last = logs.Last().Timestamp;

            double hours = (last - first).TotalHours;

            return new DailyAttendanceResult
            {
                EmpID = emp.EmpID,
                FullName = emp.FullName,
                Date = date,
                InTime = first,
                OutTime = logs.Count > 1 ? last : null,
                Hours = Math.Round(hours, 2),
                Status = hours >= 7 ? "يوم كامل" : "ناقص"
            };
        }
    }

    // ✅ نموذج نتيجة اليوم
    public class DailyAttendanceResult
    {
        public int EmpID { get; set; }
        public string FullName { get; set; } = "";
        public DateTime Date { get; set; }
        public DateTime? InTime { get; set; }
        public DateTime? OutTime { get; set; }
        public double Hours { get; set; }
        public string Status { get; set; } = "";
    }
}
