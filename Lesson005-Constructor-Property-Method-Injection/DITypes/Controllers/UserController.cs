using Microsoft.AspNetCore.Mvc;
using WebApplication1.Services;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    
    // constructor injection Iemail Service
    private readonly IEmailService _emailService;
    // property and method injection IGiftservice
    [FromServices]
    public IGiftService GiftServiceInstance { get; set; } = null!;

    public UserController(IEmailService  emailService)
    {
        _emailService = emailService;
    }
    
    [HttpGet("send-email")]
    public IActionResult SendEmail()
    {
        var response = _emailService.SendEmail();
        return Ok(response);
    }

    [HttpGet("send-gift")]
    public IActionResult SendGift()
    {
        var response = GiftServiceInstance.SendGift();
        return Ok(response);
    }

    [HttpGet("send-gift-2")]
    public IActionResult SendGift2([FromServices] IGiftService giftService)
    {
        var response = giftService.SendGift();
        return Ok(response);
    }
}