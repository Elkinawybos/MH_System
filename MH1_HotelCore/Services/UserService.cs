using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using MH1_HotelCore.Data;
using MH1_HotelCore.Models;

namespace MH1_HotelCore.Services
{
    /// <summary>
    /// خدمة إدارة المستخدمين (إضافة، تعديل، حذف، استعلام).
    /// </summary>
    public class UserService
    {
        private readonly DatabaseContext _context;

        public UserService(DatabaseContext context)
        {
            _context = context;
        }

        public SYS_USERS? GetUserById(int id)
        {
            return _context.SYS_USERS.FirstOrDefault(u => u.UserID == id);
        }

        public SYS_USERS? GetUserByUsername(string username)
        {
            return _context.SYS_USERS.FirstOrDefault(u => u.Username == username);
        }

        /// <summary>
        /// إضافة مستخدم جديد مع تخزين كلمة المرور كـ Hash.
        /// </summary>
        public void AddUser(string username, string password, string fullName, string email, int roleId, int hotelId)
        {
            var hashedPassword = HashPassword(password);

            var user = new SYS_USERS
            {
                Username = username,
                PasswordHash = hashedPassword,
                FullName = fullName,
                RoleID = roleId,
                HotelID = hotelId,
                CreatedAt = DateTime.Now,
                IsActive = true
            };

            _context.SYS_USERS.Add(user);
            _context.SaveChanges();
        }

        /// <summary>
        /// تعديل بيانات مستخدم موجود (مع تحديث كلمة المرور لو اتغيرت).
        /// </summary>
        public void UpdateUser(SYS_USERS user, string? newPassword = null)
        {
            if (!string.IsNullOrEmpty(newPassword))
            {
                user.PasswordHash = HashPassword(newPassword);
            }

            _context.SYS_USERS.Update(user);
            _context.SaveChanges();
        }

        public void DeleteUser(int id)
        {
            var user = _context.SYS_USERS.FirstOrDefault(u => u.UserID == id);
            if (user != null)
            {
                _context.SYS_USERS.Remove(user);
                _context.SaveChanges();
            }
        }

        /// <summary>
        /// دالة لتوليد SHA256 Hash من كلمة المرور.
        /// </summary>
        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            var hash = sha256.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }
    }
}
