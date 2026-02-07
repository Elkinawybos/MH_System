using System;

namespace fwpf_users.Utilities
{
    /// <summary>
    /// مدير الجلسة لتخزين بيانات المستخدم بعد تسجيل الدخول.
    /// </summary>
    public static class SessionManager
    {
        // ✅ خصائص الجلسة
        public static int UserId { get; private set; }
        public static int RoleId { get; private set; }
        public static int HotelId { get; private set; }
        public static string FullName { get; private set; } = string.Empty;
        public static string RoleName { get; private set; } = string.Empty;
        public static DateTime LoginTime { get; private set; }

        /// <summary>
        /// إنشاء جلسة جديدة بعد تسجيل الدخول.
        /// </summary>
        public static void CreateSession(int userId, int roleId, int hotelId, string fullName, string roleName)
        {
            UserId = userId;
            RoleId = roleId;
            HotelId = hotelId;
            FullName = fullName;
            RoleName = roleName;
            LoginTime = DateTime.Now;
        }

        /// <summary>
        /// التحقق من أن هناك جلسة حالية.
        /// </summary>
        public static bool IsSessionActive()
        {
            return UserId > 0 && RoleId > 0;
        }

        /// <summary>
        /// إنهاء الجلسة الحالية.
        /// </summary>
        public static void ClearSession()
        {
            UserId = 0;
            RoleId = 0;
            HotelId = 0;
            FullName = string.Empty;
            RoleName = string.Empty;
            LoginTime = DateTime.MinValue;
        }
    }
}
