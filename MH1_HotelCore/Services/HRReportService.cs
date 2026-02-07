using MH1_HotelCore.Models;
using MH1_HotelCore.Data; // ✅ علشان نجيب DatabaseContext
using Microsoft.EntityFrameworkCore;
using System.IO;
using System.Text;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace MH1_HotelCore.Services
{
    public class HRReportService
    {
        private readonly DatabaseContext _dbContext;

        public HRReportService(DatabaseContext dbContext)
        {
            _dbContext = dbContext;
        }

        // ✅ تقرير الحضور (v_AttendanceSummary)
        public async Task<List<v_AttendanceSummary>> GetAttendanceSummaryAsync()
        {
            return await _dbContext.V_AttendanceSummaries
                                   .AsNoTracking()
                                   .ToListAsync();
        }

        // ✅ تفاصيل الحضور (HR_DailyAttendanceGap)
        public async Task<List<HR_DailyAttendanceGap>> GetAttendanceDetailsAsync(int empId)
        {
            return await _dbContext.HR_DailyAttendanceGaps
                                   .Where(a => a.EmpID == empId)
                                   .AsNoTracking()
                                   .ToListAsync();
        }

        // ✅ تفاصيل الشكاوى (GuestComplaints)
        public async Task<List<GuestComplaints>> GetComplaintsDetailsAsync(int hotelId)
        {
            return await _dbContext.GuestComplaints
                                   .Where(c => c.HotelID == hotelId)
                                   .AsNoTracking()
                                   .ToListAsync();
        }

        // ✅ كفاءة الأقسام (Departments)
        public async Task<List<Departments>> GetDepartmentsEfficiencyAsync()
        {
            return await _dbContext.Departments
                                   .AsNoTracking()
                                   .ToListAsync();
        }

        // ✅ تفاصيل المبيعات اليومية (DailySalesSummary)
        public async Task<List<DailySalesSummary>> GetSalesDetailsAsync(DateTime date)
        {
            return await _dbContext.DailySalesSummaries
                                   .Where(s => s.SaleDate == date)
                                   .AsNoTracking()
                                   .ToListAsync();
        }

        // ✅ توليد تقرير نصي (TXT)
        public async Task<string> GenerateTxtReportAsync()
        {
            var attendance = await GetAttendanceSummaryAsync();
            var builder = new StringBuilder();

            builder.AppendLine("HR Attendance Summary Report");
            builder.AppendLine("-----------------------------");

            foreach (var item in attendance ?? new List<v_AttendanceSummary>())
            {
                builder.AppendLine($"EmpID: {item.EmpID}, Days: {item.CountedDays}, Absence: {item.RealAbsenceDays}");
            }

            return builder.ToString();
        }

        // ✅ توليد تقرير Word باستخدام OpenXML
        public async Task<byte[]> GenerateWordReportAsync()
        {
            var attendance = await GetAttendanceSummaryAsync();
            using var ms = new MemoryStream();

            using (var wordDoc = WordprocessingDocument.Create(ms, DocumentFormat.OpenXml.WordprocessingDocumentType.Document, true))
            {
                var mainPart = wordDoc.AddMainDocumentPart();
                mainPart.Document = new Document(new Body());

                var body = mainPart.Document.Body;
                body.Append(new Paragraph(new Run(new Text("HR Attendance Summary Report"))));
                body.Append(new Paragraph(new Run(new Text("-----------------------------------"))));

                foreach (var item in attendance ?? new List<v_AttendanceSummary>())
                {
                    body.Append(new Paragraph(new Run(new Text(
                        $"EmpID: {item.EmpID}, Days: {item.CountedDays}, Absence: {item.RealAbsenceDays}"
                    ))));
                }
            }

            return ms.ToArray();
        }

        // ✅ توليد تقرير Excel باستخدام ClosedXML
        public async Task<byte[]> GenerateExcelReportAsync()
        {
            var attendance = await GetAttendanceSummaryAsync();
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Attendance");

            worksheet.Cell(1, 1).Value = "EmpID";
            worksheet.Cell(1, 2).Value = "CountedDays";
            worksheet.Cell(1, 3).Value = "RealAbsenceDays";

            int row = 2;
            foreach (var item in attendance ?? new List<v_AttendanceSummary>())
            {
                worksheet.Cell(row, 1).Value = item.EmpID;
                worksheet.Cell(row, 2).Value = item.CountedDays;
                worksheet.Cell(row, 3).Value = item.RealAbsenceDays;
                row++;
            }

            using var ms = new MemoryStream();
            workbook.SaveAs(ms);
            return ms.ToArray();
        }
    }
}
