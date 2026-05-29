using DIDemo.Services;
using Microsoft.AspNetCore.Mvc;

namespace DIDemo.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly IEmailService _emailService;

    public UserController(IEmailService emailService)
    {
        _emailService = emailService;
    }
    // GET
    [HttpGet("")]
    public IActionResult Index()
    {
        var res = _emailService.SendEmail("babai@aol.com", "Welcome", "Thanks for signing up!");
        return Ok(res);
    }
}