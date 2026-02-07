using System;
using System.Text;
using System.Windows;
using MH1_HotelCore.Data;
using MH1_HotelCore.Services;
using fwpf_users.View;

namespace fwpf_users.View
{
    public partial class HRWindow : Window
    {
        private readonly HRReportService _reportService;

        public HRWindow()
        {
            InitializeComponent();

            var db = new DatabaseContext();
            _reportService = new HRReportService(db);
        }

        private void ShowAttendance_Click(object sender, RoutedEventArgs e)
        {
            // هنا هنعرض شاشة الحضور
            MainContent.Content = new AttendanceSummaryControl();
        }

        private void EditFingerprint_Click(object sender, RoutedEventArgs e)
        {
            // شاشة تعديل البصمة
            MainContent.Content = new EmployeeFingerprintsControl();
        }

        private void QueryFingerprint_Click(object sender, RoutedEventArgs e)
        {
            // شاشة استعلام البصمة
            MainContent.Content = new FingerprintLogsControl();
        }

        private void ShowDashboard_Click(object sender, RoutedEventArgs e)
        {
            // شاشة الـ Dashboard
            MainContent.Content = new EmployeeDashboardControl();
        }


        private async void ExportHRReportTxt(object sender, RoutedEventArgs e)
        {
            try
            {
                var reportContent = await _reportService.GenerateTxtReportAsync();

                var dlg = new Microsoft.Win32.SaveFileDialog
                {
                    Filter = "Text files (*.txt)|*.txt",
                    FileName = $"HRReport_{DateTime.Now:yyyyMMdd_HHmm}.txt"
                };

                if (dlg.ShowDialog() == true)
                {
                    System.IO.File.WriteAllText(dlg.FileName, reportContent, Encoding.UTF8);
                    MessageBox.Show("تم تصدير تقرير TXT بنجاح.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ أثناء التصدير: {ex.Message}");
            }
        }

        private async void ExportHRReportWord(object sender, RoutedEventArgs e)
        {
            try
            {
                var bytes = await _reportService.GenerateWordReportAsync();

                var dlg = new Microsoft.Win32.SaveFileDialog
                {
                    Filter = "Word Document (*.docx)|*.docx",
                    FileName = $"HRReport_{DateTime.Now:yyyyMMdd_HHmm}.docx"
                };

                if (dlg.ShowDialog() == true)
                {
                    System.IO.File.WriteAllBytes(dlg.FileName, bytes);
                    MessageBox.Show("تم تصدير تقرير Word بنجاح.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ أثناء التصدير: {ex.Message}");
            }
        }

        private async void ExportHRReportExcel(object sender, RoutedEventArgs e)
        {
            try
            {
                var bytes = await _reportService.GenerateExcelReportAsync();

                var dlg = new Microsoft.Win32.SaveFileDialog
                {
                    Filter = "Excel Workbook (*.xlsx)|*.xlsx",
                    FileName = $"HRReport_{DateTime.Now:yyyyMMdd_HHmm}.xlsx"
                };

                if (dlg.ShowDialog() == true)
                {
                    System.IO.File.WriteAllBytes(dlg.FileName, bytes);
                    MessageBox.Show("تم تصدير تقرير Excel بنجاح.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ أثناء التصدير: {ex.Message}");
            }
        }
    }
}
