using System.Text.Json.Serialization;

namespace Frontend_bruktbors.Client.Models;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum PriceRating { Low, Normal, High, Unknown }

public class ListingDetailsDto : ListingDto
{
    public int OfferCount { get; set; }
    public PriceEvaluationDto? PriceEvaluation { get; set; }
}

public class PriceEvaluationDto
{
    public PriceRating Rating { get; set; }
    public int NumberOfSales { get; set; }
}

public class PriceHistoryDto
{
    public int CurrentPrice { get; set; }
    public List<PriceChangeDto> Changes { get; set; } = new();
}

public class PriceChangeDto
{
    public int OldPrice { get; set; }
    public int NewPrice { get; set; }
    public DateTime ChangedDate { get; set; }
}