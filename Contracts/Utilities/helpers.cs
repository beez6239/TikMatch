
namespace TikMatchUtilities;

public static class Utility
{
    private readonly static int BaseWaitTime = 1000;
    public static TimeSpan GetJitterTime(int JitterMax, int? BaseTime)
    {
        var rand = new Random();
        int WaitTime = BaseTime ?? BaseWaitTime;
        int jitter = rand.Next(0, JitterMax);

        return TimeSpan.FromSeconds(WaitTime + jitter);
    }


    public static string TeleTwoStepCodeRequestMessage(string email, string platform)
    {
        string message = $"Bot need 2 step code for {platform.ToUpper()} account with {email.ToUpper()} \nThe format of the reply message should be [doe@example.com:12345]";

        return message;
    }


}