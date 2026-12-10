using Mappeinnlevering_1.Models.Enums;

namespace Mappeinnlevering_1.DTOs;



// A. prisforslag
public class PriceSuggestionDto
{
    public int CategoryId { get; set;  }
    public Condition Condition { get; set;  }
    public bool HasEnoughData { get; set;  }
    public int? SuggestedPrice { get; set;  }
    public int NumberOfSales { get; set;  }
    public string? Message { get; set;  }
}

// B. Prisvurdering
public enum PriceRating
{
    Low,
    Normal,
    High,
    Unknown
}

public class PriceEvaluationDto
{
    public int ListingId { get; set; }
    public PriceRating Rating { get; set; }
    public double NormalizedPrice { get; set; }
    public double? LowerLimit { get; set; }
    public double? UpperLimit { get; set; }
    public int NumberOfSales { get; set; }
}

public class CategoryStatsDto
{ 
    public int CategoryId { get; set; } 
    public string CategoryName { get; set; } = ""; 
    public int ActiveCount { get; set; } 
    public int SoldCount { get; set; } 
    public int RemoveCount { get; set; } 
    public double? AverageSoldPrice{ get; set; } 
    public double? MedianSoldPrice { get; set; } 
    public double? StandardDeviationSoldPrice { get; set; } 
    public double? AverageDaysToSell { get; set; } 
    public double? AverageDiscountPercent { get; set; } 
    public double? SalesRate { get; set; } 
}

public class PriceHistoryDto
{
    public int ListingId { get; set; }
    public int CurrentPrice { get; set; }
    public List<PriceChangeDto> Changes { get; set; } = new();
}

public class PriceChangeDto
{
    public int OldPrice { get; set; }
    public int NewPrice { get; set; }
    public DateTime ChangedDate { get; set; }
}

