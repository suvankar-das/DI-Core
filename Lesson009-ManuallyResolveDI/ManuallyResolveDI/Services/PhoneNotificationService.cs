namespace ManuallyResolveDI.Services;

public class PhoneNotificationService : INotificationService
{
    public string SendMessage(string message)
    {
        var data = $"From PhoneNotificationService => {message}";
        return data;
    }
}