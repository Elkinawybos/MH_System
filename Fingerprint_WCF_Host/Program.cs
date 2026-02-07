using System;
using System.ServiceModel;

namespace Fingerprint_WCF_Host
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ServiceHost host = null;
            try
            {
                // استضافة الخدمة المعرّفة في App.config
                host = new ServiceHost(typeof(FingerprintService));
                host.Open();

                Console.WriteLine("Fingerprint WCF Service is running. Press <Enter> to stop.");
                Console.ReadLine();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error starting service: {ex.Message}");
                Console.ReadLine();
            }
            finally
            {
                host?.Close();
            }
        }
    }
}
