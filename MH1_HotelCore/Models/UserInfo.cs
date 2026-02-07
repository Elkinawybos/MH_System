namespace MH1_HotelCore.Models
{
    /// <summary>
    /// كائن وسيط لنقل بيانات المستخدم بعد تسجيل الدخول
    /// </summary>
    public class UserInfo
    {
        public int UserID { get; set; }                // رقم المستخدم
        public string Username { get; set; } = string.Empty; // اسم الدخول
        public string FullName { get; set; } = string.Empty; // الاسم الكامل
        public int RoleID { get; set; }                // رقم الدور
        public string RoleName { get; set; } = string.Empty; // اسم الدور
        public int HotelID { get; set; }               // الفندق المرتبط بالمستخدم
        public bool IsActive { get; set; } = true;     // حالة التفعيل
    }
}
