using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MH1_HotelCore.Services;
using System;

namespace fwpf_users.ViewModels
{
    public partial class LoginViewModel : ObservableObject
    {
        private readonly LoginService _loginService;

        [ObservableProperty]
        private string username = string.Empty;

        [ObservableProperty]
        private string password = string.Empty;

        [ObservableProperty]
        private string message = string.Empty;

        public event Action<string>? LoginSucceeded;

        public LoginViewModel()
        {
            _loginService = new LoginService(App.DbContext);
        }

        [RelayCommand]
        private void Login()
        {
            Message = "";

            var result = _loginService.Authenticate(Username, Password);

            // ✅ رسائل Debug توضح النتيجة
            System.Windows.MessageBox.Show(
                $"[DEBUG] user={(result.user != null)}, screen={result.screen}, " +
                $"Username={Username}, Password={Password}"
            );

            if (result.user == null || string.IsNullOrEmpty(result.screen))
            {
                Message = "خطأ في اسم المستخدم أو كلمة المرور.";
                return;
            }

            // ✅ إنشاء الجلسة
            fwpf_users.Utilities.SessionManager.CreateSession(
                result.user.UserID,
                result.user.RoleID,
                result.user.HotelID,
                result.user.FullName ?? "N/A",
                result.user.Role?.RoleName ?? "User"
            );

            System.Windows.MessageBox.Show($"[DEBUG] الدخول ناجح ✅ - سيتم فتح الشاشة: {result.screen}");

            LoginSucceeded?.Invoke(result.screen);
        }
    }
}
