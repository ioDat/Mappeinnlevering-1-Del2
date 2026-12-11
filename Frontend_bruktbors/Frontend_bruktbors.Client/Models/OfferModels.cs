using System.Text.Json.Serialization;

namespace Frontend_bruktbors.Client.Models;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum OfferStatus { Pending, Accepted, Rejected, Withdrawn }

public class OfferDto
{
    public int Id { get; set; }
    public int ListingId { get; set; }
    public string BuyerId { get; set; } = "";
    public int Amount { get; set; }
    public OfferStatus Status { get; set; }
    public DateTime CreatedDate { get; set; }
}

public class FavoriteDto
{
    public int ListingId { get; set; }
    public string Title { get; set; } = "";
    public int Price { get; set; }
}