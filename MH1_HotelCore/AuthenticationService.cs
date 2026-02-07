using MH1_HotelCore.Data;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

public class AuthenticationService : IAuthenticationService
{
    private readonly DatabaseContext _context;

    public AuthenticationService(DatabaseContext context)
    {
        _context = context;
    }

    public async Task<bool> AuthenticateUser(string username, string password)
    {
        // ابحث عن المستخدم بالاسم
        var user = await _context.SYS_USERS.FirstOrDefaultAsync(u => u.Username == username);

        if (user == null)
        {
            return false; // المستخدم غير موجود
        }

        // قارن كلمة المرور (هنا يجب استخدام دالة تحقق من الـ Hash)
        // الآن سنقوم بمقارنة بسيطة كمثال
        bool isPasswordValid = (password == user.PasswordHash); // <-- هذا سطر مؤقت!

        return isPasswordValid;
    }
}
