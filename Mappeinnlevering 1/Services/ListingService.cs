using Mappeinnlevering_1.DTOs;
using Mappeinnlevering_1.Models;
using Mappeinnlevering_1.Models.Enums;
using Mappeinnlevering_1.Repositories.Interfaces;
using Mappeinnlevering_1.Services.Interfaces;

namespace Mappeinnlevering_1.Services;

public class ListingService : IListingService
{
    private readonly IListingRepository _repository;
    private readonly IAnalyticsService _analytics;

    public ListingService(IListingRepository repository, IAnalyticsService analytics)
    {
        _repository = repository;
        _analytics = analytics;
    }

    public async Task<List<ListingDto>> SearchAsync(ListingQueryDto query)
    {
        var listings = await _repository.SearchAsync(query);

        return listings.Select(l => ToDto(l, new ListingDto())).ToList();
    }

    // Inkluderer selgerens navn, antall bud og prisvurdering (krav B)
    public async Task<ListingDetailsDto?> GetByIdAsync(int id)
    {
        var listing = await _repository.GetByIdAsync(id);

        if (listing == null)
            return null;

        var dto = ToDto(listing, new ListingDetailsDto());
        dto.OfferCount = await _repository.CountOffersAsync(id);
        dto.PriceEvaluation = await _analytics.EvaluateListingPriceAsync(id);

        return dto;
    }

    public async Task<List<ListingDto>> GetMyListingsAsync(
        string sellerId)
    {
        var listings =
            await _repository.GetMyListingsAsync(sellerId);

        return listings.Select(l => ToDto(l, new ListingDto())).ToList();
    }

    public async Task<ListingDto> CreateAsync(
        CreateListingDto dto,
        string sellerId)
    {
        var listing = new Listing
        {
            Title = dto.Title,
            Description = dto.Description,
            Price = dto.Price,
            Condition = dto.Condition,
            ImageUrl = dto.ImageUrl,
            CategoryId = dto.CategoryId,
            SellerId = sellerId,
            CreatedDate = DateTime.UtcNow,
            Status = ListingStatus.Active
        };

        await _repository.AddAsync(listing);
        await _repository.SaveChangesAsync();

        return await GetByIdAsync(listing.Id)
               ?? throw new Exception("Listing could not be created");
    }

    public async Task<bool> UpdateAsync(
        int id,
        UpdateListingDto dto,
        string userId,
        bool isAdmin)
    {
        var listing = await _repository.GetByIdAsync(id);

        if (listing == null)
            return false;

        if (listing.SellerId != userId &&
            !isAdmin)
        {
            throw new UnauthorizedAccessException();
        }

        if (listing.Status == ListingStatus.Sold)
            throw new InvalidOperationException(
                "Sold listings cannot be modified.");

        listing.Title = dto.Title;
        listing.Description = dto.Description;
        listing.Condition = dto.Condition;
        listing.ImageUrl = dto.ImageUrl;

        if (listing.Price != dto.Price)
        {
            var priceChange = new PriceChange
            {
                ListingId = listing.Id,
                OldPrice = listing.Price,
                NewPrice = dto.Price,
                ChangedDate = DateTime.UtcNow
            };

            await _repository.AddPriceChangeAsync(priceChange);
        }

        listing.Price = dto.Price;

        _repository.Update(listing);

        await _repository.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(
        int id,
        string userId,
        bool isAdmin)
    {
        var listing = await _repository.GetByIdAsync(id);

        if (listing == null)
            return false;

        if (listing.SellerId != userId &&
            !isAdmin)
        {
            throw new UnauthorizedAccessException();
        }

        listing.Status = ListingStatus.Removed;

        _repository.Update(listing);

        await _repository.SaveChangesAsync();

        return true;
    }

    // Felles mapping fra entitet til DTO (brukes av både ListingDto og ListingDetailsDto)
    private static T ToDto<T>(Listing l, T dto) where T : ListingDto
    {
        dto.Id = l.Id;
        dto.Title = l.Title;
        dto.Description = l.Description;
        dto.Price = l.Price;
        dto.Condition = l.Condition;
        dto.Status = l.Status;
        dto.ImageUrl = l.ImageUrl;
        dto.CreateDate = l.CreatedDate;
        dto.SoldDate = l.SoldDate;
        dto.SoldPrice = l.SoldPrice;
        dto.CategoryId = l.CategoryId;
        dto.SellerId = l.SellerId;
        dto.SellerName = l.Seller?.FullName ?? string.Empty;
        return dto;
    }
}
