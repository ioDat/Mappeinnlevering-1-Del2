using Mappeinnlevering_1.DTOs;

namespace Mappeinnlevering_1.Services.Interfaces;

public interface IOfferService
{
    // GET /api/listings/{id}/offers (bare selger)
    Task<List<OfferDto>> GetForListingAsync(int listingId, string userId);

    // GET /api/offers/my
    Task<List<OfferDto>> GetMyOffersAsync(string buyerId);

    Task<OfferDto> CreateAsync(
        int listingId,
        string buyerId,
        CreateOfferDto dto);

    Task<bool> WithdrawAsync(int id, string userId);

    Task<bool> AcceptAsync(int id, string userId);

    Task<bool> RejectAsync(int id, string userId);
}
