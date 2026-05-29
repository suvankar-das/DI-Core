using DIContainerServiceLifetime.Models;
using DIContainerServiceLifetime.Services;
using Microsoft.AspNetCore.Mvc;

namespace DIContainerServiceLifetime.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GiftsController : ControllerBase
{
    private readonly IGiftService _giftService1;
    private readonly IGiftService _giftService2;

    public GiftsController(IGiftService giftService1, IGiftService giftService2)
    {
        _giftService1 = giftService1;
        _giftService2 = giftService2;
    }
    [HttpGet("get-all")]
    public IActionResult Get()
    {
        var result = _giftService1.GetGifts();
        return Ok(result);
    }

    [HttpPost("add-gift")]
    public IActionResult AddGift([FromBody] GiftModel gift)
    {
        var result = _giftService1.AddGift(gift);
        return Ok(result);
    }
    
    [HttpPost("add-gift-2")]
    public IActionResult AddGift2([FromBody] GiftModel gift)
    {
        var result = _giftService2.AddGift(gift);
        return Ok(result);
    }
}