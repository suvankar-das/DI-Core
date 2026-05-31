namespace TryAddDIDemo.Services;

public class EmailNotification:INotification
{
    public string SendNotification(string message)
    {
        return "Email notification sent" + " - " + message;
    }
}