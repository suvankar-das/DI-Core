using DIContainerServiceLifetime.Models;
using DIContainerServiceLifetime.Services;
using Microsoft.AspNetCore.Mvc;

namespace DIContainerServiceLifetime.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : Controller
{
    private readonly IGiftService _giftService;

    public UserController(IGiftService giftService)
    {
        _giftService = giftService;
    }
    // GET
    [HttpGet("get-all-gifts")]
    public IActionResult Get()
    {
        var gifts = _giftService.GetGifts();
        return Ok(gifts);
    }

    [HttpPost("add-gift")]
    public IActionResult AddGift([FromBody] GiftModel gift)
    {
        var result = _giftService.AddGift(gift);
        return Ok(result);
    }
}