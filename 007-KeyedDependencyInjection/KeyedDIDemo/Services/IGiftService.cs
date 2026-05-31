using KeyedDIDemo.Model;

namespace KeyedDIDemo.Services;

public interface IGiftService
{
    int AddGift(GiftModel model);
    List<GiftModel> GetGifts();
}