using LibraryBookAnalytics.Models;

namespace LibraryBookAnalytics.Data;

/// <summary>
/// Provides realistic sample books and borrowing transactions for analytics demonstration.
/// </summary>
public static class LibrarySeedData
{
    public static IReadOnlyList<Book> GetSampleBooks() =>
    [
        new("978-0132350884", "Clean Code", "Robert C. Martin", "Software Engineering", 2008, 12, 3, 45.00m, 4.8),
        new("978-0201616224", "The Pragmatic Programmer", "Andrew Hunt", "Software Engineering", 1999, 10, 2, 49.50m, 4.9),
        new("978-1492056812", "Designing Data-Intensive Applications", "Martin Kleppmann", "Data Systems", 2017, 8, 1, 55.00m, 4.9),
        new("978-0134494166", "Clean Architecture", "Robert C. Martin", "Software Engineering", 2017, 9, 4, 42.00m, 4.6),
        new("978-0262033848", "Introduction to Algorithms", "Thomas H. Cormen", "Computer Science", 2009, 15, 7, 85.00m, 4.7),
        new("978-1449373320", "Learning SQL", "Alan Beaulieu", "Data Systems", 2020, 11, 5, 39.99m, 4.5),
        new("978-0596007126", "Head First Design Patterns", "Eric Freeman", "Software Engineering", 2004, 14, 6, 44.00m, 4.7),
        new("978-0385537858", "The Phoenix Project", "Gene Kim", "DevOps & Management", 2013, 10, 4, 32.00m, 4.6),
        new("978-1942788003", "The DevOps Handbook", "Gene Kim", "DevOps & Management", 2016, 7, 2, 38.50m, 4.5),
        new("978-0134685991", "Effective Java", "Joshua Bloch", "Computer Science", 2018, 9, 3, 48.00m, 4.8)
    ];

    public static IReadOnlyList<BorrowRecord> GetSampleBorrowRecords(DateTime referenceDate) =>
    [
        new(101, "978-0132350884", "Aarav Sharma", "Computer Science", referenceDate.AddDays(-20), referenceDate.AddDays(-6), null),
        new(102, "978-1492056812", "Meera Nair", "Information Technology", referenceDate.AddDays(-18), referenceDate.AddDays(-4), null),
        new(103, "978-0201616224", "Rohan Verma", "Computer Science", referenceDate.AddDays(-10), referenceDate.AddDays(4), null),
        new(104, "978-0262033848", "Priya Menon", "Data Science", referenceDate.AddDays(-25), referenceDate.AddDays(-11), referenceDate.AddDays(-12)),
        new(105, "978-0385537858", "Karthik Rao", "Electronics", referenceDate.AddDays(-16), referenceDate.AddDays(-2), null),
        new(106, "978-0134494166", "Ananya Iyer", "Computer Science", referenceDate.AddDays(-5), referenceDate.AddDays(9), null),
        new(107, "978-1449373320", "Vikram Das", "Information Technology", referenceDate.AddDays(-14), referenceDate.AddDays(0), referenceDate.AddDays(-1))
    ];
}
