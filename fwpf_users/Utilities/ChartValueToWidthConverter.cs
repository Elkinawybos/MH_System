using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows; // 💡 تم إضافة هذا السطر للتأكد من وجوده إن كان مطلوباً

namespace fwpf_users.Utilities
{
    /// <summary>
    /// يحول القيمة الحالية (مثل عدد الحاضرين) إلى عرض (Width) كنسبة مئوية
    /// من القيمة الإجمالية (مثل إجمالي الموظفين).
    /// </summary>
    public class ChartValueToWidthConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                // [0] = القيمة الحالية (e.g., TodayStats.PresentCount)
                // [1] = القيمة القصوى (e.g., TodayStats.TotalEmployees)
                // parameter = أقصى عرض للشريط (e.g., 200)

                double currentValue = System.Convert.ToDouble(values[0]);
                double maxValue = System.Convert.ToDouble(values[1]);
                double maxWidth = System.Convert.ToDouble(parameter);

                if (maxValue == 0 || currentValue == 0)
                {
                    return 0; // لا تعرض شيئاً إذا لم تكن هناك بيانات
                }

                double percentage = currentValue / maxValue;
                return Math.Max(5, percentage * maxWidth); // نعطيه عرض 5 كحد أدنى ليظهر
            }
            catch
            {
                return 0;
            }
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}