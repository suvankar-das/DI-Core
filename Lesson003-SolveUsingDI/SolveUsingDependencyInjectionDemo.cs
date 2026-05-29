#:package Microsoft.Extensions.DependencyInjection@10.0.8

// Di set up starts
using Microsoft.Extensions.DependencyInjection;

// ==================== DEPENDENCY INJECTION SETUP ====================
// Service একটি নির্দিষ্ট কাজের জন্য আলাদা class
// Example: EmailService , PaymentService etc.

// DI container => যেখানে তুমি বলে রাখো "কে কার কাজ করবে", আর দরকার হলে সে নিজেই object বানিয়ে দেয়।
// DI container তৈরি করা হচ্ছে যেখানে সব service register হবে
IServiceCollection services = new ServiceCollection();

// IEmailService interface এর জন্য EmailService class কে Transient lifetime দিয়ে register করা হচ্ছে
// (Transient = প্রতিবার request করলে নতুন instance তৈরি হবে)
services.AddTransient<IEmailService, EmailService>();

// Provider হলো DI Container এর "কাউন্টার" — যেখান থেকে তুমি object তুলে নাও।
// services = register করার জায়গা
// provider = object নেওয়ার জায়গা
var provider = services.BuildServiceProvider();

// Container থেকে IEmailService এর instance নেওয়া হচ্ছে (আসলে EmailService দেবে)
var emailService = provider.GetService<IEmailService>();


// ==================== SERVICE USAGE ====================

// UserRegistration object তৈরি করা হচ্ছে, emailService inject করে দেওয়া হচ্ছে constructor এ
UserRegistration userRegistration = new(emailService);

// james@aol.com কে password "12345" দিয়ে register করা হচ্ছে এবং confirmation email যাবে
userRegistration.RegisterUser("james@aol.com", "12345");

// OrderProcessing object তৈরি করা হচ্ছে, একই emailService inject করা হচ্ছে
OrderProcessing orderProcessing = new(emailService);

// Order ID 1001 process হচ্ছে এবং babai@gmail.com এ order confirmation email পাঠানো হচ্ছে
orderProcessing.ProcessOrder(1001, "babai@gmail.com");

public interface IEmailService
{
    void SendEmail(string email, string subject, string message);
}


class EmailService : IEmailService
{
    public void SendEmail(string to, string subject, string body)
    {
        System.Console.WriteLine($"Email sent to {to} with subject {subject} and {body}");
    }
}

class UserRegistration
{
    private EmailService _emailService;

    public UserRegistration(IEmailService  emailService)
    {
        _emailService = new EmailService();
    }

    public void RegisterUser(string email, string password)
    {
        // todo: user registration code
        _emailService.SendEmail(email, "Welcome","Thank you for registering");
    }
}

class OrderProcessing
{
    private EmailService _emailService;

    public OrderProcessing(IEmailService  emailService)
    {
        _emailService = new EmailService();
    }

    public void ProcessOrder(int orderId,string email)
    {
        _emailService.SendEmail(email,"Order Served", $"Thank you for ordering {orderId}");
    }
}
