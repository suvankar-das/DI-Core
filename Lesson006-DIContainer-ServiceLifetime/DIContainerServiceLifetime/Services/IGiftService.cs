using DIContainerServiceLifetime.Models;

namespace DIContainerServiceLifetime.Services;

public interface IGiftService
{
    int  AddGift(GiftModel gift);
    List<GiftModel> GetGifts();
}