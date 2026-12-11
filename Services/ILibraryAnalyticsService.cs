using LibraryBookAnalytics.DTOs;
using LibraryBookAnalytics.Models;

namespace LibraryBookAnalytics.Services;

/// <summary>
/// Defines modern C# analytics operations over library books and circulation records.
/// </summary>
public interface ILibraryAnalyticsService
{
    LibrarySummaryDto GetLibrarySummary();
    IReadOnlyList<GenreAnalyticsDto> GetAnalyticsByGenre();
    IReadOnlyList<Book> GetTopRatedBooks(int count);
    IReadOnlyList<Book> GetHighDemandBooks(double minimumUtilizationRate = 0.60);
    IReadOnlyList<BorrowRecord> GetOverdueRecords(DateTime asOfDate);
    IReadOnlyList<Book> SearchBooks(string? keyword = null, string? genre = null, double? minRating = null);
    string ClassifyBookPopularity(Book book);
    Task<string> ExportAnalyticsReportAsync(string outputPath, CancellationToken cancellationToken = default);
}
