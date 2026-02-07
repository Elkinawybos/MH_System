using System;
using System.Linq;
using MH1_HotelCore.Data;
using MH1_HotelCore.Models;

namespace MH1_HotelCore.Services
{
    /// <summary>
    /// خدمة إدارة الأدوار داخل النظام.
    /// </summary>
    public class RoleService
    {
        private readonly DatabaseContext _context;

        public RoleService(DatabaseContext context)
        {
            _context = context;
        }

        /// الحصول على دور بالـ ID
        public SYS_ROL? GetRoleById(int id)
        {
            return _context.SYS_ROL.FirstOrDefault(r => r.RoleID == id);
        }

        /// الحصول على دور بالاسم
        public SYS_ROL? GetRoleByName(string roleName)
        {
            return _context.SYS_ROL.FirstOrDefault(r => r.RoleName == roleName);
        }

        /// إضافة دور جديد
        public void AddRole(string roleName, string description)
        {
            var role = new SYS_ROL
            {
                RoleName = roleName,
                Description = description,
                CreatedAt = DateTime.Now
            };

            _context.SYS_ROL.Add(role);
            _context.SaveChanges();
        }

        /// تعديل دور موجود
        public void UpdateRole(SYS_ROL role)
        {
            _context.SYS_ROL.Update(role);
            _context.SaveChanges();
        }

        /// حذف دور
        public void DeleteRole(int id)
        {
            var role = _context.SYS_ROL.FirstOrDefault(r => r.RoleID == id);
            if (role != null)
            {
                _context.SYS_ROL.Remove(role);
                _context.SaveChanges();
            }
        }

        /// الحصول على كل الأدوار
        public IQueryable<SYS_ROL> GetAllRoles()
        {
            return _context.SYS_ROL.AsQueryable();
        }
    }
}
