namespace ManuallyResolveDI.Services;

public class EmailNotificationService : INotificationService
{
    public string SendMessage(string message)
    {
        var data = $"From EmailNotificationService => {message}";
        return data;
    }
}