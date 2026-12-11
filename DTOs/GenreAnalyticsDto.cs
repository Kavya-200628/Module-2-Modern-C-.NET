namespace LibraryBookAnalytics.DTOs;

/// <summary>
/// Aggregated analytics summary grouped by book genre.
/// </summary>
public record GenreAnalyticsDto(
    string Genre,
    int DistinctTitles,
    int TotalCopies,
    int BorrowedCopies,
    double AverageRating,
    decimal TotalInventoryValue
);
