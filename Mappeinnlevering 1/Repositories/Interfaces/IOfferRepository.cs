using Mappeinnlevering_1.Models;

namespace Mappeinnlevering_1.Repositories.Interfaces;

public interface IOfferRepository
{
    Task<Offer?> GetByIdAsync(int id);

    Task<Offer?> GetPendingOfferAsync(
        int listingId,
        string buyerId);

    Task<List<Offer>> GetByListingIdAsync(int listingId);

    Task<List<Offer>> GetByBuyerIdAsync(string buyerId);

    Task AddAsync(Offer offer);

    void Update(Offer offer);

    Task SaveChangesAsync();
}
