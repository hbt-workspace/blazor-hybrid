using System.Net.NetworkInformation;

namespace InternetConnectionBot.Services;

public class InternetConnectionService
{
    public async Task<bool> IsConnectionAvailableAsync()
    {
        try
        {
            using Ping ping = new Ping();

            byte[] buffer = new byte[32];

            PingReply reply = await ping.SendPingAsync(
                "google.com",
                1000,
                buffer
            );

            return reply.Status == IPStatus.Success;
        }
        catch
        {
            return false;
        }
    }
}
