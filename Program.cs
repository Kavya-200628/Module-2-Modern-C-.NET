using LibraryBookAnalytics.Data;
using LibraryBookAnalytics.Services;

namespace LibraryBookAnalytics;

public static class Program
{
    public static async Task Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        DateTime today = DateTime.Today;

        var books = LibrarySeedData.GetSampleBooks();
        var borrowRecords = LibrarySeedData.GetSampleBorrowRecords(today);

        ILibraryAnalyticsService analyticsService = new LibraryAnalyticsService(books, borrowRecords);

        bool exit = false;
        while (!exit)
        {
            PrintMenu();
            Console.Write("Select an option (1-7): ");
            string? choice = Console.ReadLine()?.Trim();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    DisplaySummary(analyticsService);
                    break;
                case "2":
                    DisplayGenreAnalytics(analyticsService);
                    break;
                case "3":
                    DisplayTopRatedAndDemand(analyticsService);
                    break;
                case "4":
                    DisplayOverdueBooks(analyticsService, today);
                    break;
                case "5":
                    SearchCatalog(analyticsService);
                    break;
                case "6":
                    string savedPath = await analyticsService.ExportAnalyticsReportAsync("library-analytics-report.txt");
                    Console.WriteLine($"Report exported asynchronously to: {savedPath}");
                    break;
                case "7":
                    exit = true;
                    Console.WriteLine("Exiting Library Book Analytics System. Goodbye!");
                    break;
                default:
                    Console.WriteLine("Invalid selection. Please enter a number between 1 and 7.");
                    break;
            }

            Console.WriteLine();
        }
    }

    private static void PrintMenu()
    {
        Console.WriteLine("==================================================");
        Console.WriteLine("      Library Book Analytics System (.NET 8)      ");
        Console.WriteLine("==================================================");
        Console.WriteLine("1. View Overall Library Summary");
        Console.WriteLine("2. View Analytics Grouped by Genre (LINQ)");
        Console.WriteLine("3. View Top-Rated & High-Demand Books");
        Console.WriteLine("4. View Overdue Borrow Records");
        Console.WriteLine("5. Search Books by Keyword / Genre / Rating");
        Console.WriteLine("6. Export Analytics Report to Text File (Async)");
        Console.WriteLine("7. Exit");
        Console.WriteLine("--------------------------------------------------");
    }

    private static void DisplaySummary(ILibraryAnalyticsService service)
    {
        var summary = service.GetLibrarySummary();
        Console.WriteLine("--- Overall Library Summary ---");
        Console.WriteLine($"Distinct Titles      : {summary.TotalDistinctTitles}");
        Console.WriteLine($"Total Copies         : {summary.TotalBookCopies}");
        Console.WriteLine($"Borrowed Copies      : {summary.CurrentlyBorrowedCopies}");
        Console.WriteLine($"Available Copies     : {summary.AvailableCopies}");
        Console.WriteLine($"Catalog Valuation    : ${summary.TotalCatalogValuation:N2}");
        Console.WriteLine($"Overall Avg Rating   : {summary.OverallAverageRating:F2} / 5.0");
        Console.WriteLine($"Most Popular Genre   : {summary.MostPopularGenre}");
    }

    private static void DisplayGenreAnalytics(ILibraryAnalyticsService service)
    {
        Console.WriteLine("--- Genre-Wise Circulation & Rating Analytics ---");
        Console.WriteLine($"{"Genre",-24} | {"Titles",6} | {"Borrowed",8} | {"Avg Rating",10} | {"Value",12}");
        Console.WriteLine(new string('-', 70));

        foreach (var item in service.GetAnalyticsByGenre())
        {
            Console.WriteLine($"{item.Genre,-24} | {item.DistinctTitles,6} | {item.BorrowedCopies,3}/{item.TotalCopies,-4} | {item.AverageRating,10:F2} | ${item.TotalInventoryValue,10:N2}");
        }
    }

    private static void DisplayTopRatedAndDemand(ILibraryAnalyticsService service)
    {
        Console.WriteLine("--- Top 3 Highest Rated Books ---");
        foreach (var book in service.GetTopRatedBooks(3))
        {
            string tag = service.ClassifyBookPopularity(book);
            Console.WriteLine($"* {book.Title} ({book.Author}) - Rating: {book.AverageRating:F1} | [{tag}]");
        }

        Console.WriteLine("
--- High-Demand Books (>= 60% Checked Out) ---");
        foreach (var book in service.GetHighDemandBooks(0.60))
        {
            double utilization = (double)book.BorrowedCopies / book.TotalCopies * 100;
            Console.WriteLine($"* {book.Title} - {book.BorrowedCopies}/{book.TotalCopies} copies borrowed ({utilization:F0}%)");
        }
    }

    private static void DisplayOverdueBooks(ILibraryAnalyticsService service, DateTime today)
    {
        var overdue = service.GetOverdueRecords(today);
        Console.WriteLine($"--- Overdue Borrow Records (As of {today:yyyy-MM-dd}) ---");
        if (overdue.Count == 0)
        {
            Console.WriteLine("No overdue books found.");
            return;
        }

        foreach (var record in overdue)
        {
            Console.WriteLine($"Record #{record.RecordId} | ISBN: {record.Isbn} | Member: {record.MemberName} ({record.MemberDepartment}) | Overdue by {record.GetOverdueDays(today)} day(s)");
        }
    }

    private static void SearchCatalog(ILibraryAnalyticsService service)
    {
        Console.Write("Enter title/author keyword (or leave blank): ");
        string? keyword = Console.ReadLine();

        Console.Write("Enter genre filter (or leave blank): ");
        string? genre = Console.ReadLine();

        Console.Write("Enter minimum rating (e.g., 4.7 or leave blank): ");
        string? ratingInput = Console.ReadLine();
        double? minRating = double.TryParse(ratingInput, out double parsed) ? parsed : null;

        var results = service.SearchBooks(keyword, genre, minRating);
        Console.WriteLine($"
Found {results.Count} matching book(s):");
        foreach (var book in results)
        {
            Console.WriteLine($"- [{book.Isbn}] {book.Title} by {book.Author} | Genre: {book.Genre} | Rating: {book.AverageRating:F1} | Available: {book.AvailableCopies}/{book.TotalCopies}");
        }
    }
}
