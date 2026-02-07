using System;
// ... أي using أخرى لديك ...

namespace Fingerprint_DeviceWrapper
{
    public class FingerprintDeviceAccess
    {
        public string CaptureAndGetTemplateAsString(string ip, int port)
        {
            try
            {
                // الكود الخاص بك هنا للاتصال بالجهاز
                // ...
                // ...
                string template = "some_template_from_device"; // مثال
                return template;
            }
            catch (Exception ex)
            {
                // يمكنك هنا تسجيل الخطأ في ملف log
                Console.WriteLine(ex.Message);

                // ✅ تم إضافة هذا السطر: في حالة الفشل، أرجع قيمة فارغة
                return null;
            }
        }
    }
}
