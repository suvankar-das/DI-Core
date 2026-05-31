using KeyedDIDemo.Model;
using KeyedDIDemo.Services;
using Microsoft.AspNetCore.Mvc;

namespace KeyedDIDemo.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GiftController : ControllerBase
{
    
    private readonly IGiftService _giftServiceOffLine;
    private readonly IGiftService _giftServiceOnLine;

    public GiftController([FromKeyedServices("OfflineGiftServiceKey")]IGiftService giftServiceOffline
        ,[FromKeyedServices("OnlineGiftServiceKey")]IGiftService giftServiceOnline)
    {
        _giftServiceOffLine = giftServiceOffline;
        _giftServiceOnLine = giftServiceOnline;
    }
   
    [HttpGet("get-offline-gifts")]
    public IActionResult GetOfflineGifts()
    {
        return Ok(_giftServiceOffLine.GetGifts());
    }

    [HttpPost("add-offline-gift")]
    public IActionResult AddOffLineGift([FromBody] GiftModel giftModel)
    {
        var Id =  _giftServiceOffLine.AddGift(giftModel);
        return Ok(Id);
    }
    
    [HttpGet("get-online-gifts")]
    public IActionResult GetOnlineGifts()
    {
        return Ok(_giftServiceOnLine.GetGifts());
    }

    [HttpPost("add-online-gift")]
    public IActionResult AddOnLineGift([FromBody] GiftModel giftModel)
    {
        var Id =  _giftServiceOnLine.AddGift(giftModel);
        return Ok(Id);
    }
}