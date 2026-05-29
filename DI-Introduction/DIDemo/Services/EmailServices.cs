namespace DIDemo.Services;

public class EmailServices : IEmailService
{
    public string SendEmail(string to, string subject, string body)
    {
        return $"Email sent to {to}, subject: {subject}, body: {body}";
    }
}