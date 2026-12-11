namespace LibraryBookAnalytics.DTOs;

/// <summary>
/// High-level snapshot of library catalog and circulation metrics.
/// </summary>
public record LibrarySummaryDto(
    int TotalDistinctTitles,
    int TotalBookCopies,
    int CurrentlyBorrowedCopies,
    int AvailableCopies,
    decimal TotalCatalogValuation,
    double OverallAverageRating,
    string MostPopularGenre
);
