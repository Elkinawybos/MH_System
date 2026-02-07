using System.Windows;
using MH1_HotelCore.Data;
using MH1_HotelCore.Services;
using fwpf_users.ViewModels;
using fwpf_users.View;

namespace fwpf_users.View
{
    public partial class HotelSupervisorWindow : Window
    {
        private readonly OperationalReportService _reportService;

        public HotelSupervisorWindow()
        {
            InitializeComponent();

            var db = new DatabaseContext();
            _reportService = new OperationalReportService(db);

            DataContext = new HotelDashboardControlViewModel();
        }

        private void ShowDashboard_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new HotelDashboardControl
            {
                DataContext = new HotelDashboardControlViewModel()
            };
        }

        private void ShowAttendance_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("لوحة الحضور سيتم تفعيلها لاحقًا.");
        }

        private void ShowComplaints_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("لوحة الشكاوى سيتم تفعيلها لاحقًا.");
        }

        private void ShowSales_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("لوحة المبيعات سيتم تفعيلها لاحقًا.");
        }

        private void ShowDepartments_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("لوحة الأقسام سيتم تفعيلها لاحقًا.");
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
