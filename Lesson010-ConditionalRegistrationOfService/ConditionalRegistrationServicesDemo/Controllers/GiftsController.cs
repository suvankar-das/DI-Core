using ConditionalRegistrationServicesDemo.DTO;
using ConditionalRegistrationServicesDemo.Services;
using Microsoft.AspNetCore.Mvc;

namespace ConditionalRegistrationServicesDemo.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GiftsController : ControllerBase
{
    private readonly IGiftService _giftService;

    public GiftsController(IGiftService giftService)
    {
        _giftService = giftService;
    }

    // GET
    [HttpGet("get-gifts")]
    public IActionResult GetAllGifts()
    {
        var gifts = _giftService.GetGifts();
        return Ok(gifts);
    }

    [HttpPost("add-gift")]
    public IActionResult AddGift([FromBody] GiftDto gift)
    {
        int response = _giftService.AddGift(gift);
        return Ok(response);
    }
}