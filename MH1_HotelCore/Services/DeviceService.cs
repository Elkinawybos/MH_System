using MH1_HotelCore.Data;
using MH1_HotelCore.Models;
using Microsoft.EntityFrameworkCore;

namespace MH1_HotelCore.Services
{
    /// <summary>
    /// خدمة إدارة أجهزة البصمة والمستخدمين واللوجات
    /// </summary>
    public class DeviceService
    {
        private readonly DatabaseContext _dbContext;

        public DeviceService(DatabaseContext dbContext)
        {
            _dbContext = dbContext;
        }

        // ✅ جلب كل الأجهزة
        public async Task<List<HR_FingerprintDevices>> GetDevicesAsync()
        {
            return await _dbContext.HR_FingerprintDevices
                                   .AsNoTracking()
                                   .ToListAsync();
        }

        // ✅ تحديث جهاز معين
        public async Task UpdateDeviceAsync(HR_FingerprintDevices device)
        {
            _dbContext.HR_FingerprintDevices.Update(device);
            await _dbContext.SaveChangesAsync();
        }

        // ✅ جلب كل المستخدمين المرتبطين بالبصمة
        public async Task<List<HR_FingerprintUsers>> GetFingerprintUsersAsync()
        {
            return await _dbContext.HR_FingerprintUsers
                                   .AsNoTracking()
                                   .ToListAsync();
        }

        // ✅ جلب كل اللوجات الخاصة بالبصمة
        public async Task<List<HR_FingerprintLogs>> GetFingerprintLogsAsync()
        {
            return await _dbContext.HR_FingerprintLogs
                                   .AsNoTracking()
                                   .ToListAsync();
        }
    }
}
