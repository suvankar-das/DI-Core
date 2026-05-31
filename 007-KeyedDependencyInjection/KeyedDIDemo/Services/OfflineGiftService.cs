using KeyedDIDemo.Model;

namespace KeyedDIDemo.Services;

public class OfflineGiftService : IGiftService
{
    private readonly List<GiftModel> _gifts = [];

    public int AddGift(GiftModel model)
    {
        model.Id = _gifts.Count + 1;
        _gifts.Add(model);
        return model.Id;
    }

    public List<GiftModel> GetGifts()
    {
        return _gifts;
    }
}