using Mappeinnlevering_1.Data;
using Mappeinnlevering_1.DTOs;
using Mappeinnlevering_1.Models;
using Mappeinnlevering_1.Models.Enums;
using Mappeinnlevering_1.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Mappeinnlevering_1.Repositories;

public class ListingRepository : IListingRepository
{
    private readonly ApplicationDbContext _context;

    public ListingRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET /api/listings: bare aktive annonser, med filtre og sortering
    public async Task<List<Listing>> SearchAsync(ListingQueryDto query)
    {
        IQueryable<Listing> listings = _context.Listings
            .Include(l => l.Seller)
            .Where(l => l.Status == ListingStatus.Active);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            string pattern = $"%{query.Search.Trim()}%";
            listings = listings.Where(l =>
                EF.Functions.Like(l.Title, pattern) ||
                (l.Description != null && EF.Functions.Like(l.Description, pattern)));
        }

        if (query.CategoryId != null)
            listings = listings.Where(l => l.CategoryId == query.CategoryId);

        if (query.Condition != null)
            listings = listings.Where(l => l.Condition == query.Condition);

        if (query.MinPrice != null)
            listings = listings.Where(l => l.Price >= query.MinPrice);

        if (query.MaxPrice != null)
            listings = listings.Where(l => l.Price <= query.MaxPrice);

        listings = query.Sort switch
        {
            "price_asc" => listings.OrderBy(l => l.Price),
            "price_desc" => listings.OrderByDescending(l => l.Price),
            _ => listings.OrderByDescending(l => l.CreatedDate) // newest
        };

        return await listings.ToListAsync();
    }

    public async Task<List<Listing>> GetMyListingsAsync(
        string sellerId)
    {
        return await _context.Listings
            .Include(l => l.Seller)
            .Where(l => l.SellerId == sellerId)
            .ToListAsync();
    }

    public async Task<Listing?> GetByIdAsync(int id)
    {
        return await _context.Listings
            .Include(l => l.Seller)
            .FirstOrDefaultAsync(l => l.Id == id);
    }

    public async Task<int> CountOffersAsync(int listingId)
    {
        return await _context.Offers.CountAsync(o => o.ListingId == listingId);
    }

    public async Task AddAsync(Listing listing)
    {
        await _context.Listings.AddAsync(listing);
    }

    public async Task AddPriceChangeAsync(
        PriceChange priceChange)
    {
        await _context.PriceChanges.AddAsync(priceChange);
    }

    public void Update(Listing listing)
    {
        // Annonsen er allerede sporet når den er hentet med GetByIdAsync.
        // Da finner EF endringene selv, og selgeren (Include) blir ikke markert som endret.
        if (_context.Entry(listing).State == EntityState.Detached)
        {
            _context.Listings.Update(listing);
        }
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
