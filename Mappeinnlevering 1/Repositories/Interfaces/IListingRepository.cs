using Mappeinnlevering_1.DTOs;
using Mappeinnlevering_1.Models;

namespace Mappeinnlevering_1.Repositories.Interfaces;

public interface IListingRepository
{
    Task<List<Listing>> SearchAsync(ListingQueryDto query);

    Task<List<Listing>> GetMyListingsAsync(string sellerId);

    Task<Listing?> GetByIdAsync(int id);

    Task<int> CountOffersAsync(int listingId);

    Task AddAsync(Listing listing);

    Task AddPriceChangeAsync(PriceChange priceChange);

    void Update(Listing listing);

    Task SaveChangesAsync();
}
