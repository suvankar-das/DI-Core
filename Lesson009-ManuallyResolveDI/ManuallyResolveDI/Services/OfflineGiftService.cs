namespace ManuallyResolveDI.Services;

public class OfflineGiftService:IGiftService
{
    private readonly List<GiftDTO> _gifts = [];
    public int AddGifts(GiftDTO gift)
    {
        gift.Id = _gifts.Count + 1;
        _gifts.Add(gift);
        return gift.Id;
    }
    public List<GiftDTO> GetGifts()
    {
        return  _gifts;
    }
}