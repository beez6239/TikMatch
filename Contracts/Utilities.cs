namespace Utilities;

public static class Utility
{
    public static string TeleTwoStepCodeRequestMessage(string email, string platform)
    {
        string message = $"Bot need 2 step code for {platform.ToUpper()} account with {email.ToUpper()} \nThe format of the reply message should be [doe@example.com:12345]";
        
        return message;
    }
}