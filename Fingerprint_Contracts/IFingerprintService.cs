using System.ServiceModel;

namespace Fingerprint_Contracts
{
    [ServiceContract]
    public interface IFingerprintService
    {
        [OperationContract]
        FingerprintResponseDTO CaptureFingerprint(FingerprintRequestDTO request);
    }
}
