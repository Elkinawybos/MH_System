using System.Windows;
using MH1_HotelCore.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq; // علشان نستخدم ToList

namespace fwpf_users
{
    public partial class App : Application
    {
        public static DatabaseContext DbContext { get; private set; } = null!;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseSqlServer("Data Source=D1IT\\SQLEXPRESS;Initial Catalog=MH1_DB;Integrated Security=True;TrustServerCertificate=True;Encrypt=False;MultipleActiveResultSets=True")
                .Options;

            DbContext = new DatabaseContext(options);

            // ✅ رسائل Debug للتأكد من الاتصال
            try
            {
                var users = DbContext.SYS_USERS.ToList();
                MessageBox.Show($"[DEBUG] الاتصال ناجح ✅ - عدد المستخدمين في SYS_USERS: {users.Count}");

                foreach (var u in users)
                {
                    MessageBox.Show($"[DEBUG] UserID={u.UserID}, Username={u.Username}, PasswordHash={u.PasswordHash}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"[DEBUG] خطأ في الاتصال بقاعدة البيانات ❌: {ex.Message}");
            }

            new View.LoginWindow().Show();
        }
    }
}
