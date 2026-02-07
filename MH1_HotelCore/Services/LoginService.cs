using System;
using System.Linq;
using MH1_HotelCore.Data;
using MH1_HotelCore.Models;

namespace MH1_HotelCore.Services
{
    public class LoginService
    {
        private readonly DatabaseContext _context;

        public LoginService(DatabaseContext context)
        {
            _context = context;
        }

        // مقارنة مباشرة مع الباسورد المخزن في الجدول + رسائل Debug
        public bool ValidateLogin(string username, string password)
        {
            Console.WriteLine($"[DEBUG] محاولة تسجيل دخول: Username={username}, Password={password}");

            var user = _context.SYS_USERS
                .FirstOrDefault(u => u.Username.Trim().ToLower() == username.Trim().ToLower());

            if (user == null)
            {
                Console.WriteLine("[DEBUG] لم يتم العثور على المستخدم في قاعدة البيانات");
                return false;
            }

            Console.WriteLine($"[DEBUG] المستخدم موجود: Username={user.Username}, PasswordHash={user.PasswordHash}");

            if (user.PasswordHash.Trim() == password.Trim())
            {
                Console.WriteLine("[DEBUG] كلمة السر صحيحة ✅");
                return true;
            }
            else
            {
                Console.WriteLine("[DEBUG] كلمة السر غير مطابقة ❌");
                return false;
            }
        }

        public SYS_USERS? GetLoggedUser(string username)
        {
            return _context.SYS_USERS.FirstOrDefault(u => u.Username.Trim().ToLower() == username.Trim().ToLower());
        }

        public bool IsUserActive(string username)
        {
            var user = _context.SYS_USERS.FirstOrDefault(u => u.Username.Trim().ToLower() == username.Trim().ToLower());
            return user != null && user.IsActive;
        }

        public (SYS_USERS? user, string screen) Authenticate(string username, string password)
        {
            if (!ValidateLogin(username, password))
                return (null, string.Empty);

            var user = GetLoggedUser(username);
            if (user == null || !user.IsActive)
            {
                Console.WriteLine("[DEBUG] المستخدم غير موجود أو غير مفعل ❌");
                return (null, string.Empty);
            }

            string screen = user.RoleID switch
            {
                1 => "SystemAdminWindow",
                2 => "HRWindow",
                3 => "QualityWindow",
                4 => "AccountsWindow",
                5 => "HotelSupervisorWindow",
                6 => "SettingsWindow",
                _ => string.Empty
            };

            Console.WriteLine($"[DEBUG] الدخول ناجح ✅ - سيتم فتح الشاشة: {screen}");

            return (user, screen);
        }
    }
}
