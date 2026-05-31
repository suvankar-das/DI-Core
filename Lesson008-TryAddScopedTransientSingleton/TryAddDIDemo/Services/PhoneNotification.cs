namespace TryAddDIDemo.Services;

public class PhoneNotification:INotification
{
    public string SendNotification(string message)
    {
        return "Phone notification sent" + " - " + message;
    }
}