using System;
using System.Collections.ObjectModel;
using OxyPlot;
using OxyPlot.Series;
using OxyPlot.Axes;
using System.Windows.Media;

namespace fwpf_users.ViewModels
{
    public class SystemAdminDashboardViewModel
    {
        public SystemAdminDashboardViewModel()
        {
            // قيم افتراضية لحين ربط الخدمة الحقيقية
            OpenAlerts = new()
            {
                new() { Time = "10:15", Message = "تأخير في مزامنة جهاز البصمة" },
                new() { Time = "11:00", Message = "استخدام عالي للذاكرة" }
            };
        }

        // ✅ عدد المستخدمين
        public int UsersCount { get; } = 120;

        // ✅ عدد الفنادق
        public int HotelsCount { get; } = 8;

        // ✅ عدد المعاملات اليومية
        public int TransactionsToday { get; } = 25;

        // ✅ حالة النظام
        public string SystemStatus { get; } = "نشط";
        public Brush SystemStatusColor { get; } = Brushes.LightGreen;
        public string SystemStatusDetails { get; } = "كل الخدمات تعمل بشكل طبيعي";

        // ✅ قاعدة البيانات
        public string DbStatus { get; } = "متصل";
        public Brush DbStatusColor { get; } = Brushes.LightGreen;
        public int DbLatency { get; } = 120;

        // ✅ أجهزة البصمة
        public int FingerprintDevicesConnected { get; } = 5;
        public string FingerprintLastSync { get; } = "12:30:00";

        // ✅ النسخ الاحتياطية
        public string LastBackupStatus { get; } = "OK";
        public string LastBackupDate { get; } = "2025-12-11 23:00";

        // ✅ التنبيهات
        public ObservableCollection<AlertItem> OpenAlerts { get; }

        // ✅ مؤشرات الأداء
        public int CpuUsage { get; } = 35;
        public int RamUsage { get; } = 68;
        public int ComplaintsToday { get; } = 3;
        public decimal SalesToday { get; } = 5400.75m;
    }

    public class AlertItem
    {
        public string Time { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }
}
