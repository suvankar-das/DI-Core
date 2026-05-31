namespace ManuallyResolveDI.Services;

public interface IGiftService
{
    int AddGifts(GiftDTO gift);
    List<GiftDTO> GetGifts();
}