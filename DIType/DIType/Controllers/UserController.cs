using DIType.Services;
using Microsoft.AspNetCore.Mvc;

namespace DIType.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly IGiftService _giftService;
    //private readonly IEmailService _emailService;
    
    // property injection instead of constructor injection
    public IEmailService _emailServiceInstance { get; set; } = null!;
    
    public UserController(IEmailService emailService, IGiftService giftService)
    {
        //_emailService = emailService;
        _emailServiceInstance =  emailService;
        _giftService = giftService;
    }
    
    
    // GET
    [HttpGet("")]
    public IActionResult Index()
    {
        //var emailResp = _emailService.SendEmail();
        var emailResp = _emailServiceInstance.SendEmail();
        var giftResp = _giftService.SendGift();
        var finalResp = emailResp +" - "+giftResp;
        return Ok(finalResp);
    }
}