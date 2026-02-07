using System;
using System.Linq;
using System.Text;
using MH1_HotelCore.Data;
using MH1_HotelCore.Models;

namespace fwpf_users.Services   // ✅ مطابق لمسار الملف داخل مشروع fwpf_users
{
    /// <summary>
    /// خدمة تقارير النظام (إحصائيات أساسية من قاعدة البيانات).
    /// </summary>
    public class SystemReportService
    {
        private readonly DatabaseContext _context;

        public SystemReportService(DatabaseContext context)
        {
            _context = context;
        }

        /// <summary>
        /// يبني تقرير نصي بسيط عن حالة النظام.
        /// </summary>
        public string GenerateReport()
        {
            var sb = new StringBuilder();
            sb.AppendLine($"System Report - {DateTime.Now:yyyy-MM-dd HH:mm}");
            sb.AppendLine(new string('-', 60));

            try
            {
                var usersCount = _context.SYS_USERS.Count();
                var hotelsCount = _context.Hotels.Count();
                var transactionsToday = _context.POS_Transactions
                    .Count(t => t.TransactionDate.Date == DateTime.Today);

                sb.AppendLine($"Users: {usersCount}");
                sb.AppendLine($"Hotels: {hotelsCount}");
                sb.AppendLine($"Transactions today: {transactionsToday}");
            }
            catch (Exception ex)
            {
                sb.AppendLine($"Error reading DB: {ex.Message}");
            }

            sb.AppendLine(new string('-', 60));
            sb.AppendLine("End of report.");

            return sb.ToString();
        }

        /// <summary>
        /// إرجاع عدد المستخدمين.
        /// </summary>
        public int GetUsersCount() => _context.SYS_USERS.Count();

        /// <summary>
        /// إرجاع عدد الفنادق.
        /// </summary>
        public int GetHotelsCount() => _context.Hotels.Count();

        /// <summary>
        /// إرجاع عدد المعاملات اليوم.
        /// </summary>
        public int GetTransactionsToday() =>
            _context.POS_Transactions.Count(t => t.TransactionDate.Date == DateTime.Today);
    }
}
