using MH1_HotelCore.Data;
using MH1_HotelCore.Models;
using Microsoft.EntityFrameworkCore;
using System.Text;
using System.IO;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace MH1_HotelCore.Services
{
    /// <summary>
    /// خدمة تقارير النظام (إحصائيات + توليد تقارير)
    /// </summary>
    public class SystemReportService
    {
        private readonly DatabaseContext _dbContext;

        public SystemReportService(DatabaseContext dbContext)
        {
            _dbContext = dbContext;
        }

        // ✅ عدد المستخدمين
        public async Task<int> GetUsersCountAsync()
        {
            return await _dbContext.SYS_USERS.CountAsync();
        }

        // ✅ عدد الفنادق
        public async Task<int> GetHotelsCountAsync()
        {
            return await _dbContext.Hotels.CountAsync();
        }

        // ✅ عدد العمليات المسجلة في اللوج
        public async Task<int> GetSystemLogsCountAsync()
        {
            return await _dbContext.SystemLogs.CountAsync();
        }

        // ✅ توليد تقرير نصي
        public async Task<string> GenerateTxtReportAsync()
        {
            var usersCount = await GetUsersCountAsync();
            var hotelsCount = await GetHotelsCountAsync();
            var logsCount = await GetSystemLogsCountAsync();

            var builder = new StringBuilder();
            builder.AppendLine("System Report");
            builder.AppendLine("-------------");
            builder.AppendLine($"Users: {usersCount}");
            builder.AppendLine($"Hotels: {hotelsCount}");
            builder.AppendLine($"System Logs: {logsCount}");

            return builder.ToString();
        }

        // ✅ توليد تقرير Word باستخدام OpenXML
        public async Task<byte[]> GenerateWordReportAsync()
        {
            var usersCount = await GetUsersCountAsync();
            var hotelsCount = await GetHotelsCountAsync();
            var logsCount = await GetSystemLogsCountAsync();

            using var ms = new MemoryStream();
            using (var wordDoc = WordprocessingDocument.Create(ms, DocumentFormat.OpenXml.WordprocessingDocumentType.Document, true))
            {
                var mainPart = wordDoc.AddMainDocumentPart();
                mainPart.Document = new Document(new Body());

                var body = mainPart.Document.Body;
                body.Append(new Paragraph(new Run(new Text("System Report"))));
                body.Append(new Paragraph(new Run(new Text("----------------"))));
                body.Append(new Paragraph(new Run(new Text($"Users: {usersCount}"))));
                body.Append(new Paragraph(new Run(new Text($"Hotels: {hotelsCount}"))));
                body.Append(new Paragraph(new Run(new Text($"System Logs: {logsCount}"))));
            }

            return ms.ToArray();
        }

        // ✅ توليد تقرير Excel باستخدام ClosedXML
        public async Task<byte[]> GenerateExcelReportAsync()
        {
            var usersCount = await GetUsersCountAsync();
            var hotelsCount = await GetHotelsCountAsync();
            var logsCount = await GetSystemLogsCountAsync();

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("SystemReport");

            worksheet.Cell(1, 1).Value = "Metric";
            worksheet.Cell(1, 2).Value = "Value";

            worksheet.Cell(2, 1).Value = "Users";
            worksheet.Cell(2, 2).Value = usersCount;

            worksheet.Cell(3, 1).Value = "Hotels";
            worksheet.Cell(3, 2).Value = hotelsCount;

            worksheet.Cell(4, 1).Value = "System Logs";
            worksheet.Cell(4, 2).Value = logsCount;

            using var ms = new MemoryStream();
            workbook.SaveAs(ms);
            return ms.ToArray();
        }
    }
}
