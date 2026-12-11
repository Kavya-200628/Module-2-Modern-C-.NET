using System.Text;
using LibraryBookAnalytics.DTOs;
using LibraryBookAnalytics.Models;

namespace LibraryBookAnalytics.Services;

/// <summary>
/// Implements LINQ queries, pattern matching, delegates/lambdas, and async I/O for library analytics.
/// </summary>
public class LibraryAnalyticsService : ILibraryAnalyticsService
{
    private readonly IReadOnlyList<Book> _books;
    private readonly IReadOnlyList<BorrowRecord> _borrowRecords;

    public LibraryAnalyticsService(IEnumerable<Book> books, IEnumerable<BorrowRecord> borrowRecords)
    {
        _books = books?.ToList() ?? throw new ArgumentNullException(nameof(books));
        _borrowRecords = borrowRecords?.ToList() ?? throw new ArgumentNullException(nameof(borrowRecords));
    }

    public LibrarySummaryDto GetLibrarySummary()
    {
        if (_books.Count == 0)
        {
            return new LibrarySummaryDto(0, 0, 0, 0, 0m, 0.0, "N/A");
        }

        var genreStats = GetAnalyticsByGenre();
        var topGenre = genreStats
            .OrderByDescending(g => g.BorrowedCopies)
            .Select(g => g.Genre)
            .FirstOrDefault() ?? "N/A";

        return new LibrarySummaryDto(
            TotalDistinctTitles: _books.Count,
            TotalBookCopies: _books.Sum(b => b.TotalCopies),
            CurrentlyBorrowedCopies: _books.Sum(b => b.BorrowedCopies),
            AvailableCopies: _books.Sum(b => b.AvailableCopies),
            TotalCatalogValuation: _books.Sum(b => b.TotalCopies * b.ReplacementCost),
            OverallAverageRating: Math.Round(_books.Average(b => b.AverageRating), 2),
            MostPopularGenre: topGenre
        );
    }

    public IReadOnlyList<GenreAnalyticsDto> GetAnalyticsByGenre()
    {
        return _books
            .GroupBy(b => b.Genre)
            .Select(group => new GenreAnalyticsDto(
                Genre: group.Key,
                DistinctTitles: group.Count(),
                TotalCopies: group.Sum(b => b.TotalCopies),
                BorrowedCopies: group.Sum(b => b.BorrowedCopies),
                AverageRating: Math.Round(group.Average(b => b.AverageRating), 2),
                TotalInventoryValue: group.Sum(b => b.TotalCopies * b.ReplacementCost)
            ))
            .OrderByDescending(dto => dto.BorrowedCopies)
            .ToList();
    }

    public IReadOnlyList<Book> GetTopRatedBooks(int count)
    {
        return _books
            .OrderByDescending(b => b.AverageRating)
            .ThenByDescending(b => b.BorrowedCopies)
            .Take(Math.Max(1, count))
            .ToList();
    }

    public IReadOnlyList<Book> GetHighDemandBooks(double minimumUtilizationRate = 0.60)
    {
        return _books
            .Where(b => b.TotalCopies > 0 && (double)b.BorrowedCopies / b.TotalCopies >= minimumUtilizationRate)
            .OrderByDescending(b => (double)b.BorrowedCopies / b.TotalCopies)
            .ToList();
    }

    public IReadOnlyList<BorrowRecord> GetOverdueRecords(DateTime asOfDate)
    {
        return _borrowRecords
            .Where(r => r.IsOverdue(asOfDate))
            .OrderByDescending(r => r.GetOverdueDays(asOfDate))
            .ToList();
    }

    public IReadOnlyList<Book> SearchBooks(string? keyword = null, string? genre = null, double? minRating = null)
    {
        IEnumerable<Book> query = _books;

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            query = query.Where(b =>
                b.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                b.Author.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                b.Isbn.Contains(keyword, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(genre))
        {
            query = query.Where(b => b.Genre.Equals(genre, StringComparison.OrdinalIgnoreCase));
        }

        if (minRating.HasValue)
        {
            query = query.Where(b => b.AverageRating >= minRating.Value);
        }

        return query.OrderBy(b => b.Title).ToList();
    }

    /// <summary>
    /// Uses C# switch expressions with relational and property patterns to classify book demand.
    /// </summary>
    public string ClassifyBookPopularity(Book book) => book switch
    {
        { TotalCopies: 0 } => "No Inventory",
        { AverageRating: >= 4.8 } b when (double)b.BorrowedCopies / b.TotalCopies >= 0.70 => "Bestseller - High Demand",
        { AverageRating: >= 4.5 } => "Highly Rated",
        { AvailableCopies: 0 } => "Fully Checked Out",
        _ => "Standard Circulation"
    };

    public async Task<string> ExportAnalyticsReportAsync(string outputPath, CancellationToken cancellationToken = default)
    {
        var summary = GetLibrarySummary();
        var genres = GetAnalyticsByGenre();

        var sb = new StringBuilder();
        sb.AppendLine("==========================================================");
        sb.AppendLine("           LIBRARY BOOK ANALYTICS SUMMARY REPORT          ");
        sb.AppendLine("==========================================================");
        sb.AppendLine($"Generated At         : {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        sb.AppendLine($"Total Titles         : {summary.TotalDistinctTitles}");
        sb.AppendLine($"Total Copies         : {summary.TotalBookCopies}");
        sb.AppendLine($"Borrowed Copies      : {summary.CurrentlyBorrowedCopies}");
        sb.AppendLine($"Available Copies     : {summary.AvailableCopies}");
        sb.AppendLine($"Catalog Valuation    : ${summary.TotalCatalogValuation:N2}");
        sb.AppendLine($"Overall Avg Rating   : {summary.OverallAverageRating:F2} / 5.0");
        sb.AppendLine($"Most Popular Genre   : {summary.MostPopularGenre}");
        sb.AppendLine();
        sb.AppendLine("GENRE BREAKDOWN:");
        sb.AppendLine("----------------------------------------------------------");

        foreach (var g in genres)
        {
            sb.AppendLine($"{g.Genre,-24} | Titles: {g.DistinctTitles,2} | Borrowed: {g.BorrowedCopies,2}/{g.TotalCopies,2} | Avg Rating: {g.AverageRating:F2}");
        }

        await File.WriteAllTextAsync(outputPath, sb.ToString(), cancellationToken);
        return Path.GetFullPath(outputPath);
    }
}
