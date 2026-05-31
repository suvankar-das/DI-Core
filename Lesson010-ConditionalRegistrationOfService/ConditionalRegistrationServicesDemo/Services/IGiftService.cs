using ConditionalRegistrationServicesDemo.DTO;

namespace ConditionalRegistrationServicesDemo.Services;

public interface IGiftService
{
    List<GiftDto> GetGifts();
    int AddGift(GiftDto gift);
}