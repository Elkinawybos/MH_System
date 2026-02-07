using System;
using System.Text;
using System.Windows;
using MH1_HotelCore.Data;
using MH1_HotelCore.Services;
using fwpf_users.View;

namespace fwpf_users.View
{
    public partial class SystemAdminWindow : Window
    {
        private readonly SystemReportService _reportService;

        public SystemAdminWindow()
        {
            InitializeComponent();

            _reportService = new SystemReportService(App.DbContext);

        }

        private void OpenHRWindow(object sender, RoutedEventArgs e)
        {
            new HRWindow().ShowDialog();
        }

        private void OpenFingerprintDevicesWindow(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new FingerprintDevicesControl();
        }

        private void OpenAccountsWindow(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("فتح شاشة المبيعات (Accounts)...");
        }

        private void OpenQualityWindow(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("فتح شاشة الشكاوى (Quality)...");
        }

        private void OpenSupervisorWindow(object sender, RoutedEventArgs e)
        {
            new HotelSupervisorWindow().ShowDialog();
        }

        private void OpenProjectHealthWindow(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("فتح شاشة متابعة صحة المشروع...");
        }

        private void OpenSettingsWindow(object sender, RoutedEventArgs e)
        {
            new SettingsWindow().ShowDialog();
        }

        private void ManageUsers(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("فتح شاشة إدارة المستخدمين...");
        }

        private void ManageRoles(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("فتح شاشة إدارة الأدوار...");
        }

        private void Logout(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private async void ExportSystemAdminReportTxt(object sender, RoutedEventArgs e)
        {
            try
            {
                var reportContent = await _reportService.GenerateTxtReportAsync();

                var dlg = new Microsoft.Win32.SaveFileDialog
                {
                    Filter = "Text files (*.txt)|*.txt",
                    FileName = $"SystemAdminReport_{DateTime.Now:yyyyMMdd_HHmm}.txt"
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

        private async void ExportSystemAdminReportWord(object sender, RoutedEventArgs e)
        {
            try
            {
                var bytes = await _reportService.GenerateWordReportAsync();

                var dlg = new Microsoft.Win32.SaveFileDialog
                {
                    Filter = "Word Document (*.docx)|*.docx",
                    FileName = $"SystemAdminReport_{DateTime.Now:yyyyMMdd_HHmm}.docx"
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

        private async void ExportSystemAdminReportExcel(object sender, RoutedEventArgs e)
        {
            try
            {
                var bytes = await _reportService.GenerateExcelReportAsync();

                var dlg = new Microsoft.Win32.SaveFileDialog
                {
                    Filter = "Excel Workbook (*.xlsx)|*.xlsx",
                    FileName = $"SystemAdminReport_{DateTime.Now:yyyyMMdd_HHmm}.xlsx"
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
