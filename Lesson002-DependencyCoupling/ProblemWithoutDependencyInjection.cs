UserRegistration userRegistration = new();
userRegistration.RegisterUser("james@aol.com", "12345");

OrderProcessing orderProcessing = new();
orderProcessing.ProcessOrder(1001, "babai@gmail.com");


class EmailService
{
    public void SendEmail(string to, string subject, string body)
    {
        System.Console.WriteLine($"Email sent to {to} with subject {subject} and {body}");
    }
}

class UserRegistration
{
    private EmailService _emailService;

    public UserRegistration()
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

    public OrderProcessing()
    {
        _emailService = new EmailService();
    }

    public void ProcessOrder(int orderId,string email)
    {
        _emailService.SendEmail(email,"Order Served", $"Thank you for ordering {orderId}");
    }
}

/*
 * Issue with this approach:
 * 1. Tight Coupling: UserRegistration and OrderProcessing are tightly coupled to EmailService
 * 2. Difficult to Test: Hard to mock EmailService for unit testing
 * 3. Code Duplication: Each class creates its own instance of EmailService
 * 4. Reduced Flexibility: Cannot easily switch to a different email service implementation
 */