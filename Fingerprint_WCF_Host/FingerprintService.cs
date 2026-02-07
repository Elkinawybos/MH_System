using Fingerprint_Contracts;
using Fingerprint_DeviceWrapper;
using System;

namespace Fingerprint_WCF_Host
{
    public class FingerprintService : IFingerprintService
    {
        public FingerprintResponseDTO CaptureFingerprint(FingerprintRequestDTO request)
        {
            var response = new FingerprintResponseDTO { Success = false };

            if (request == null || string.IsNullOrWhiteSpace(request.IpAddress) || request.Port <= 0)
            {
                response.Message = "Invalid request data. IP Address and Port are required.";
                return response;
            }

            try
            {
                var device = new FingerprintDeviceAccess();

                // =========================================================================
                //      >>> التعديل النهائي والحقيقي هنا <<<
                //  تم استبدال الاسم الوهمي بالاسم الصحيح من الكلاس الخاص بك
                // =========================================================================
                string template = device.CaptureAndGetTemplateAsString(request.IpAddress, request.Port);


                if (!string.IsNullOrEmpty(template))
                {
                    response.Success = true;
                    response.TemplateBase64 = template;
                    response.Message = "Fingerprint template captured successfully.";
                }
                else
                {
                    response.Message = "Failed to capture template. The device returned an empty or null template.";
                }
            }
            catch (Exception ex)
            {
                response.Message = $"An unexpected error occurred in the WCF service: {ex.Message}";
            }

            return response;
        }
    }
}
