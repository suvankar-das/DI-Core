using DIContainerServiceLifetime.Models;

namespace DIContainerServiceLifetime.Services;

public class GiftService : IGiftService
{
    private List<GiftModel> _gifts = new ();

    public int AddGift(GiftModel gift)
    {
        gift.Id = _gifts.Count + 1;
        _gifts.Add(gift);
        return _gifts.Count;
    }

    public List<GiftModel> GetGifts()
    {
        return  _gifts;
    }
}