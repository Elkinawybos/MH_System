using System;
using System.Linq;
using MH1_HotelCore.Data;
using MH1_HotelCore.DTOs;

namespace MH1_HotelCore.Services
{
    /// <summary>
    /// خدمة استخراج تقارير تشغيلية (الحضور، المبيعات، الشكاوى، فعالية الأقسام).
    /// </summary>
    public class OperationalReportService
    {
        private readonly DatabaseContext _context;

        public OperationalReportService(DatabaseContext context)
        {
            _context = context;
        }

        // ✅ ملخص الحضور
        public AttendanceSummaryDto GetAttendanceSummary(DateTime date)
        {
            var present = _context.AttendanceLogs.Count(a => a.LogTime.Date == date.Date && a.Status == "Present");
            var absent = _context.AttendanceLogs.Count(a => a.LogTime.Date == date.Date && a.Status == "Absent");

            return new AttendanceSummaryDto
            {
                Present = present,
                Absent = absent
            };
        }

        // ✅ ملخص المبيعات اليومية
        public (decimal TodayTotal, decimal YesterdayTotal) GetDailySales(DateTime date)
        {
            var todayTotal = _context.POS_Transactions
                .Where(t => t.TransactionDate.Date == date.Date)
                .Sum(t => t.TotalPrice);

            var yesterdayTotal = _context.POS_Transactions
                .Where(t => t.TransactionDate.Date == date.AddDays(-1).Date)
                .Sum(t => t.TotalPrice);

            return (todayTotal, yesterdayTotal);
        }

        // ✅ ملخص الشكاوى
        public ComplaintsSummaryDto GetComplaintsSummary(DateTime date)
        {
            var newComplaints = _context.GuestComplaints.Count(c => c.ComplaintDate.HasValue &&
                                                                    c.ComplaintDate.Value.Date == date.Date &&
                                                                    c.ResolutionStatus == "New");

            var inProgress = _context.GuestComplaints.Count(c => c.ComplaintDate.HasValue &&
                                                                 c.ComplaintDate.Value.Date == date.Date &&
                                                                 c.ResolutionStatus == "InProgress");

            var closed = _context.GuestComplaints.Count(c => c.ComplaintDate.HasValue &&
                                                             c.ComplaintDate.Value.Date == date.Date &&
                                                             c.ResolutionStatus == "Closed");

            return new ComplaintsSummaryDto
            {
                New = newComplaints,
                InProgress = inProgress,
                Closed = closed
            };
        }

        // ✅ فعالية الأقسام (استخدم الجدول المناسب اللي فيه DepartmentName و EfficiencyPercent)
        public DepartmentEfficiencyDto[] GetDepartmentEfficiency(DateTime date)
        {
            var data = _context.DailySalesSummaries
                .Where(d => d.SaleDate.HasValue && d.SaleDate.Value.Date == date.Date)
                .Select(d => new DepartmentEfficiencyDto
                {
                    Name = d.ProductName ?? string.Empty,   // لو عندك DepartmentName ضيفه هنا
                    Efficiency = d.TotalRevenue.HasValue ? (double)d.TotalRevenue.Value : 0
                })
                .ToArray();

            return data;
        }

        // ✅ تفاصيل المبيعات
        public SalesDetailDto[] GetSalesDetails(DateTime date)
        {
            var details = _context.POS_Transactions
                .Where(t => t.TransactionDate.Date == date.Date)
                .GroupBy(t => new { t.ItemID, t.PaymentMethod })
                .Select(g => new SalesDetailDto
                {
                    ProductName = g.Key.ItemID.ToString(), // أو اربطها بجدول المنتجات لو موجود
                    PaymentMethod = g.Key.PaymentMethod ?? string.Empty,
                    TotalRevenue = g.Sum(x => x.TotalPrice),
                    TotalUnitsSold = g.Sum(x => x.Quantity)
                })
                .ToArray();

            return details;
        }
    }
}
