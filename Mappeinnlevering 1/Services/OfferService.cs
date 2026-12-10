using Mappeinnlevering_1.DTOs;
using Mappeinnlevering_1.Models;
using Mappeinnlevering_1.Models.Enums;
using Mappeinnlevering_1.Repositories.Interfaces;
using Mappeinnlevering_1.Services.Interfaces;

namespace Mappeinnlevering_1.Services;

// Feil kastes slik og blir til statuskoder i OffersController:
// KeyNotFoundException -> 404, UnauthorizedAccessException -> 403,
// InvalidOperationException -> 400 (egen annonse / under 50 %) eller 409
public class OfferService : IOfferService
{
    private readonly IOfferRepository _offerRepository;
    private readonly IListingRepository _listingRepository;

    public OfferService(
        IOfferRepository offerRepository,
        IListingRepository listingRepository)
    {
        _offerRepository = offerRepository;
        _listingRepository = listingRepository;
    }

    public async Task<List<OfferDto>> GetForListingAsync(int listingId, string userId)
    {
        var listing = await _listingRepository.GetByIdAsync(listingId)
                      ?? throw new KeyNotFoundException();

        if (listing.SellerId != userId)
            throw new UnauthorizedAccessException();

        var offers = await _offerRepository.GetByListingIdAsync(listingId);
        return offers.Select(ToDto).ToList();
    }

    public async Task<List<OfferDto>> GetMyOffersAsync(string buyerId)
    {
        var offers = await _offerRepository.GetByBuyerIdAsync(buyerId);
        return offers.Select(ToDto).ToList();
    }

    public async Task<OfferDto> CreateAsync(
        int listingId,
        string buyerId,
        CreateOfferDto dto)
    {
        var listing = await _listingRepository.GetByIdAsync(listingId)
                      ?? throw new KeyNotFoundException();

        if (listing.SellerId == buyerId)
            throw new InvalidOperationException(
                "Cannot make offer on your own listing.");

        if (listing.Status != ListingStatus.Active)
            throw new InvalidOperationException(
                "Listing must be active.");

        if (dto.Amount < listing.Price * 0.5)
            throw new InvalidOperationException(
                "Offer must be at least 50% of asking price.");

        var existingOffer =
            await _offerRepository.GetPendingOfferAsync(
                listingId,
                buyerId);

        if (existingOffer != null)
        {
            throw new InvalidOperationException(
                "You already have a pending offer for this listing.");
        }

        var offer = new Offer
        {
            ListingId = listingId,
            BuyerId = buyerId,
            Amount = dto.Amount,
            Status = OfferStatus.Pending,
            CreatedDate = DateTime.UtcNow
        };

        await _offerRepository.AddAsync(offer);
        await _offerRepository.SaveChangesAsync();

        return ToDto(offer);
    }

    // Bare budgiver kan trekke sitt eget bud
    public async Task<bool> WithdrawAsync(int id, string userId)
    {
        var offer = await _offerRepository.GetByIdAsync(id);

        if (offer == null)
            return false;

        if (offer.BuyerId != userId)
            throw new UnauthorizedAccessException();

        if (offer.Status != OfferStatus.Pending)
            throw new InvalidOperationException(
                "Only pending offers can be withdrawn.");

        offer.Status = OfferStatus.Withdrawn;

        _offerRepository.Update(offer);

        await _offerRepository.SaveChangesAsync();

        return true;
    }

    // Bare selger kan akseptere. Alt lagres med én SaveChanges, som er én transaksjon.
    public async Task<bool> AcceptAsync(int id, string userId)
    {
        var offer = await _offerRepository.GetByIdAsync(id);

        if (offer == null)
            return false;

        var listing =
            await _listingRepository.GetByIdAsync(
                offer.ListingId);

        if (listing == null)
            return false;

        if (listing.SellerId != userId)
            throw new UnauthorizedAccessException();

        if (offer.Status != OfferStatus.Pending)
            throw new InvalidOperationException(
                "Only pending offers can be accepted.");

        if (listing.Status != ListingStatus.Active)
            throw new InvalidOperationException(
                "Listing must be active.");

        offer.Status = OfferStatus.Accepted;

        listing.Status = ListingStatus.Sold;
        listing.SoldDate = DateTime.UtcNow;
        listing.SoldPrice = offer.Amount;

        _offerRepository.Update(offer);

        _listingRepository.Update(listing);

        var otherOffers =
            await _offerRepository.GetByListingIdAsync(
                offer.ListingId);

        foreach (var otherOffer in otherOffers)
        {
            if (otherOffer.Id != offer.Id &&
                otherOffer.Status == OfferStatus.Pending)
            {
                otherOffer.Status =
                    OfferStatus.Rejected;

                _offerRepository.Update(otherOffer);
            }
        }

        await _offerRepository.SaveChangesAsync();

        return true;
    }

    // Bare selger kan avslå
    public async Task<bool> RejectAsync(int id, string userId)
    {
        var offer = await _offerRepository.GetByIdAsync(id);

        if (offer == null)
            return false;

        var listing = await _listingRepository.GetByIdAsync(offer.ListingId);

        if (listing == null)
            return false;

        if (listing.SellerId != userId)
            throw new UnauthorizedAccessException();

        if (offer.Status != OfferStatus.Pending)
            throw new InvalidOperationException(
                "Only pending offers can be rejected.");

        offer.Status = OfferStatus.Rejected;

        _offerRepository.Update(offer);

        await _offerRepository.SaveChangesAsync();

        return true;
    }

    private static OfferDto ToDto(Offer o)
    {
        return new OfferDto
        {
            Id = o.Id,
            ListingId = o.ListingId,
            BuyerId = o.BuyerId,
            Amount = o.Amount,
            Status = o.Status,
            CreatedDate = o.CreatedDate
        };
    }
}
