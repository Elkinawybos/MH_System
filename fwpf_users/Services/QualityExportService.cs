using ClosedXML.Excel;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using fwpf_users.Models;

namespace fwpf_users.Services
{
    public class QualityExportService
    {
        public void ExportToExcel(List<QualityRecord> data, string filePath)
        {
            using var wb = new XLWorkbook();
            var ws = wb.AddWorksheet("Quality Report");

            ws.Cell(1, 1).Value = "Employee";
            ws.Cell(1, 2).Value = "Department";
            ws.Cell(1, 3).Value = "Attendance";
            ws.Cell(1, 4).Value = "Score";
            ws.Cell(1, 5).Value = "Complaints";
            ws.Cell(1, 6).Value = "Last Evaluation";

            int row = 2;
            foreach (var r in data)
            {
                ws.Cell(row, 1).Value = r.EmployeeName;
                ws.Cell(row, 2).Value = r.Department;
                ws.Cell(row, 3).Value = r.AttendanceRate;
                ws.Cell(row, 4).Value = r.EvaluationScore;
                ws.Cell(row, 5).Value = r.ComplaintsCount;
                ws.Cell(row, 6).Value = r.LastEvaluationDate;
                row++;
            }

            wb.SaveAs(filePath);
        }

        public void ExportToWord(List<QualityRecord> data, string filePath)
        {
            using var doc = WordprocessingDocument.Create(filePath, WordprocessingDocumentType.Document);

            // ✅ لازم نضيف Document قبل ما نستخدم Body
            var main = doc.AddMainDocumentPart();
            main.Document = new Document(new Body());

            var body = main.Document.Body;

            body.Append(new Paragraph(new Run(new Text("Quality Report"))));

            foreach (var r in data)
            {
                body.Append(new Paragraph(new Run(new Text(
                    $"{r.EmployeeName} - {r.Department} - Score: {r.EvaluationScore}"
                ))));
            }

            main.Document.Save();
        }
    }
}
