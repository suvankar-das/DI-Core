using ManuallyResolveDI.Services;
using Microsoft.AspNetCore.Mvc;

namespace ManuallyResolveDI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GiftsController : ControllerBase
{
    private readonly IServiceProvider _serviceProvider;

    public GiftsController(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }
    
    [HttpGet("get-online-gifts")]
    public IActionResult Get()
    {
        // resolving dependency manually using IServiceProvider and GetRequiredService
        // GetRequiredService => Throws exception (MOST USED)
        // GetService => nullable and NOT throws exception(least use)
        var giftService = _serviceProvider.GetRequiredService<IGiftService>();
        var gifts = giftService.GetGifts();
        return Ok(gifts);
    }

    [HttpPost("send-online-gifts")]
    public IActionResult Post([FromBody] GiftDTO gift)
    {
        // resolving dependency manually using IServiceProvider
        var giftService = _serviceProvider.GetRequiredService<IGiftService>();
        var gifts = giftService.AddGifts(gift);
        return Ok(gifts);
    }
}