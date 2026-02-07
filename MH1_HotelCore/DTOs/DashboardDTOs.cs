using System.Runtime.Serialization;

namespace MH1_HotelCore.DTOs
{
    /// <summary>
    /// تفاصيل المبيعات اليومية (للـ Dashboard).
    /// </summary>
    [DataContract]
    public class SalesDetailDto
    {
        [DataMember]
        public string ProductName { get; set; } = string.Empty;

        [DataMember]
        public string PaymentMethod { get; set; } = string.Empty;

        [DataMember]
        public decimal TotalRevenue { get; set; }

        [DataMember]
        public int TotalUnitsSold { get; set; }
    }

    /// <summary>
    /// فعالية الأقسام (للـ Dashboard).
    /// </summary>
    [DataContract]
    public class DepartmentEfficiencyDto
    {
        [DataMember]
        public string Name { get; set; } = string.Empty;

        [DataMember]
        public double Efficiency { get; set; }
    }

    /// <summary>
    /// ملخص الحضور (عدد الحاضرين والغياب).
    /// </summary>
    [DataContract]
    public class AttendanceSummaryDto
    {
        [DataMember]
        public int Present { get; set; }

        [DataMember]
        public int Absent { get; set; }
    }

    /// <summary>
    /// ملخص الشكاوى (جديدة، قيد المعالجة، مغلقة).
    /// </summary>
    [DataContract]
    public class ComplaintsSummaryDto
    {
        [DataMember]
        public int New { get; set; }

        [DataMember]
        public int InProgress { get; set; }

        [DataMember]
        public int Closed { get; set; }
    }
}
