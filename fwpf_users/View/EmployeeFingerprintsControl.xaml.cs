using System.Windows.Controls;
using fwpf_users.ViewModels;

namespace fwpf_users.View
{
    public partial class EmployeeFingerprintsControl : UserControl
    {
        private readonly EmployeeFingerprintsViewModel _vm;

        public EmployeeFingerprintsControl()
        {
            InitializeComponent();
            _vm = new EmployeeFingerprintsViewModel();
            DataContext = _vm;
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            _vm.FilterEmployees(((TextBox)sender).Text);
        }

        private async void AddFingerprint_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            await _vm.AddFingerprintAsync();
        }

        private async void DeleteFingerprint_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            await _vm.DeleteFingerprintAsync();
        }

        private async void ReplaceFingerprint_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            await _vm.ReplaceFingerprintAsync();
        }
    }
}
