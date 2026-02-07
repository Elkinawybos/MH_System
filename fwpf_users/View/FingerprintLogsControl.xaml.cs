using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using fwpf_users.ViewModels;

namespace fwpf_users.View
{
    public partial class FingerprintLogsControl : UserControl
    {
        private readonly FingerprintLogsViewModel _vm;

        public FingerprintLogsControl()
        {
            InitializeComponent();
            _vm = new FingerprintLogsViewModel();
            DataContext = _vm;
        }

        private async void Search_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                await _vm.ExecuteSearchAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ أثناء تنفيذ البحث:\n{ex.Message}");
            }
        }
    }
}
