using Mappeinnlevering_1.DTOs;

namespace Mappeinnlevering_1.Services.Interfaces;

public interface IListingService
{
    Task<List<ListingDto>> SearchAsync(ListingQueryDto query);

    Task<List<ListingDto>> GetMyListingsAsync(
        string sellerId);

    Task<ListingDetailsDto?> GetByIdAsync(int id);

    Task<ListingDto> CreateAsync(
        CreateListingDto dto,
        string sellerId);

    Task<bool> UpdateAsync(
        int id,
        UpdateListingDto dto,
        string userId,
        bool isAdmin);

    Task<bool> DeleteAsync(
        int id,
        string userId,
        bool isAdmin);
}
