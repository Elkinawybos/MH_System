using System.Runtime.Serialization;

namespace Fingerprint_Contracts
{
    /// <summary>
    /// كائن لنقل بيانات الطلب إلى خدمة البصمة.
    /// </summary>
    [DataContract]
    public class FingerprintRequestDTO
    {
        [DataMember]
        public string IpAddress { get; set; }

        [DataMember]
        public int Port { get; set; }

        // يمكن إضافة أي بيانات أخرى هنا مستقبلاً، مثل رقم الموظف
        // [DataMember]
        // public int EmployeeId { get; set; }
    }

    /// <summary>
    /// كائن لنقل بيانات الرد من خدمة البصمة.
    /// </summary>
    [DataContract]
    public class FingerprintResponseDTO
    {
        [DataMember]
        public bool Success { get; set; }

        [DataMember]
        public string Message { get; set; }

        [DataMember]
        public string TemplateBase64 { get; set; } // قالب البصمة المحول إلى نص
    }


}
