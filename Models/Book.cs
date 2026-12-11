namespace LibraryBookAnalytics.Models;

/// <summary>
/// Represents a book in the library catalog using modern C# record types and init-only properties.
/// </summary>
public record Book(
    string Isbn,
    string Title,
    string Author,
    string Genre,
    int PublicationYear,
    int TotalCopies,
    int AvailableCopies,
    decimal ReplacementCost,
    double AverageRating
)
{
    public int BorrowedCopies => TotalCopies - AvailableCopies;
    public bool IsAvailable => AvailableCopies > 0;
}
