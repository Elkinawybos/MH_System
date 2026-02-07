using System.ServiceModel;
using Fingerprint_Contracts;
using System.Threading.Tasks;

public class FingerprintServiceClient
{
    private IFingerprintService? _channel; // <-- تم إضافة '?' لإصلاح التحذير
    private readonly string _endpointAddress;

    public FingerprintServiceClient(string endpointAddress = "net.tcp://localhost:8080/FingerprintService")
    {
        _endpointAddress = endpointAddress;
    }

    public async Task<FingerprintResponseDTO> CaptureFingerprintAsync(string deviceIp, int devicePort)
    {
        var binding = new NetTcpBinding();
        var factory = new ChannelFactory<IFingerprintService>(binding, new EndpointAddress(_endpointAddress));
        _channel = factory.CreateChannel();

        try
        {
            var request = new FingerprintRequestDTO
            {
                IpAddress = deviceIp,
                Port = devicePort
            };

            var response = await Task.Run(() => _channel.CaptureFingerprint(request));

            ((IClientChannel)_channel).Close();
            return response;
        }
        catch (Exception ex)
        {
            ((IClientChannel?)_channel)?.Abort(); // <-- تم إضافة '?' هنا أيضًا
            return new FingerprintResponseDTO { Success = false, Message = ex.Message };
        }
    }
}
