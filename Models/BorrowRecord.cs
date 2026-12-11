namespace LibraryBookAnalytics.Models;

/// <summary>
/// Tracks an individual book checkout transaction.
/// </summary>
public record BorrowRecord(
    int RecordId,
    string Isbn,
    string MemberName,
    string MemberDepartment,
    DateTime BorrowedDate,
    DateTime DueDate,
    DateTime? ReturnedDate
)
{
    public bool IsReturned => ReturnedDate.HasValue;

    public bool IsOverdue(DateTime referenceDate) =>
        !IsReturned && referenceDate.Date > DueDate.Date;

    public int GetOverdueDays(DateTime referenceDate) =>
        IsOverdue(referenceDate) ? (referenceDate.Date - DueDate.Date).Days : 0;
}
