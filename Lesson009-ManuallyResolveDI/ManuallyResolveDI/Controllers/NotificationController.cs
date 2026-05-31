using ManuallyResolveDI.Services;
using Microsoft.AspNetCore.Mvc;

namespace ManuallyResolveDI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NotificationController : ControllerBase
{
    private readonly IEnumerable<INotificationService> _services;

    public NotificationController(IEnumerable<INotificationService> services)
    {
        _services = services;
    }
    
    [HttpPost("send-notification")]
    public IActionResult Index()
    {
        var messageOutput = "";
        foreach (var service in _services)
        {
            messageOutput += service.SendMessage("A sample notification message") + Environment.NewLine;
        }
        return Ok(messageOutput);
    }
}