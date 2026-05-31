using Microsoft.AspNetCore.Mvc;
using TryAddDIDemo.Services;

namespace TryAddDIDemo.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NotificationController : ControllerBase
{
    private readonly INotification _emailNotification;
    private readonly INotification _phoneNotification;
    
    
    public NotificationController(
        [FromKeyedServices("EmailNotification")]INotification emailNotification,
        [FromKeyedServices("PhoneNotification")]INotification phoneNotification)
    {
        _emailNotification = emailNotification;
        _phoneNotification = phoneNotification;
    }
    
    
    // GET
    [HttpGet("send-notification")]
    public IActionResult Index()
    {
        var emailNotification = _emailNotification.SendNotification("Email Notification message here..");
        var phoneNotification = _phoneNotification.SendNotification("Phone Notification message here..");
        var finalOutput = emailNotification +" - "+ phoneNotification;
        return Ok(finalOutput);
    }
}