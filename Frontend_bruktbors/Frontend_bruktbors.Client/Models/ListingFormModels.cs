using System.ComponentModel.DataAnnotations;

namespace Frontend_bruktbors.Client.Models;

public class ListingForm
{
    [Required(ErrorMessage = "Skriv inn en tittel.")]
    [MaxLength(100, ErrorMessage = "Tittelen kan være maks 100 tegn.")]
    public string Title { get; set; } = "";

    [MaxLength(2000, ErrorMessage = "Beskrivelsen kan være maks 2000 tegn.")]
    public string? Description { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Prisen må være minst 1 kr.")]
    public int Price { get; set; }

    public Condition Condition { get; set; } = Condition.Good;

    [Range(1, int.MaxValue, ErrorMessage = "Velg en kategori.")]
    public int CategoryId { get; set; }

    [Url(ErrorMessage = "Bildeadressen må være en gyldig URL.")]
    public string? ImageUrl { get; set; }
}

public class PriceSuggestionDto
{
    public bool HasEnoughData { get; set; }
    public int? SuggestedPrice { get; set; }
    public int NumberOfSales { get; set; }
}