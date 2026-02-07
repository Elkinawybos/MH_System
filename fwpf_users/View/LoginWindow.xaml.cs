using System.Windows;
using fwpf_users.ViewModels;

namespace fwpf_users.View
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();

            // ✅ تعيين DataContext بشكل صريح
            var vm = new LoginViewModel();
            DataContext = vm;
            vm.LoginSucceeded += OpenNextWindow;
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is LoginViewModel vm)
            {
                // ✅ تمرير كلمة السر من PasswordBox
                vm.Password = PasswordBox.Password;
                vm.LoginCommand.Execute(null);
            }
        }

        private void OpenNextWindow(string screen)
        {
            // ✅ رسالة Debug للتأكد من اسم الشاشة
            MessageBox.Show($"[DEBUG] محاولة فتح نافذة: {screen}");

            Window? nextWindow = screen switch
            {
                "SystemAdminWindow" => new SystemAdminWindow(),
                "HRWindow" => new HRWindow(),
                "QualityWindow" => new QualityWindow(),
                "AccountsWindow" => new AccountsWindow(),
                "HotelSupervisorWindow" => new HotelSupervisorWindow(),
                "SettingsWindow" => new SettingsWindow(),
                _ => null
            };

            if (nextWindow == null)
            {
                MessageBox.Show($"[DEBUG] لم يتم العثور على نافذة باسم: {screen}");
                return;
            }

            nextWindow.Show();
            this.Close();
        }
    }
}
