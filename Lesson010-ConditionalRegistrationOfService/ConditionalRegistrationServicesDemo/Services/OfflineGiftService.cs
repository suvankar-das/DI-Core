using ConditionalRegistrationServicesDemo.DTO;

namespace ConditionalRegistrationServicesDemo.Services;

public class OfflineGiftService : IGiftService
{
    private readonly List<GiftDto> _gifts = [];
    private readonly string _key = "";
    public OfflineGiftService(string? key)
    {
        _key = key;
    }
    
    public List<GiftDto> GetGifts()
    {
        return _gifts;
    }

    public int AddGift(GiftDto gift)
    {
        gift.Id = _gifts.Count + 1;
        gift.GiftType = "Offline";
        gift.Name = _key;
        _gifts.Add(gift);
        return gift.Id;
    }
}