using System.Globalization;
using System.Text.Json.Serialization;

namespace Frontend_bruktbors.Client.Models;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum Condition { New, LikeNew, Good, Used, Defect }

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ListingStatus { Active, Sold, Removed }

public class ListingDto
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public int Price { get; set; }
    public Condition Condition { get; set; }
    public ListingStatus Status { get; set; }
    public string? ImageUrl { get; set; }
    public DateTime CreateDate { get; set; }
    public int CategoryId { get; set; }
    public string SellerId { get; set; } = "";
    public string SellerName { get; set; } = "";
}

public class CategoryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}

// Felles visning av pris og tilstand på norsk
public static class Display
{
    private static readonly CultureInfo Nb = new("nb-NO");

    public static string Date(DateTime d) => d.ToLocalTime().ToString("d. MMMM yyyy", Nb);

    public static string Price(int price) => price.ToString("N0", Nb) + " kr";

    public static string Condition(Condition c) => c switch
    {
        Models.Condition.New => "Ny",
        Models.Condition.LikeNew => "Som ny",
        Models.Condition.Good => "God",
        Models.Condition.Used => "Brukt",
        _ => "Defekt"
    };
    
    public static string Status(ListingStatus s) => s switch
    {
        ListingStatus.Active => "Til salgs",
        ListingStatus.Sold => "Solgt",
        _ => "Fjernet"
    };

    public static string Offer(OfferStatus s) => s switch
    {
        OfferStatus.Pending => "Venter på svar",
        OfferStatus.Accepted => "Akseptert",
        OfferStatus.Rejected => "Avslått",
        _ => "Trukket"
    };
    
}

