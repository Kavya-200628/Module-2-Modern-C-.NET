# Library Book Analytics System (Module 2 – Modern C# & .NET)

## Project Overview
A console-based **Library Book Analytics System** built with **.NET 8** and **Modern C#**. The application demonstrates idiomatic modern C# capabilities—including `record` types, pattern matching with `switch` expressions, LINQ aggregations, collection expressions, nullable reference types, and asynchronous file I/O (`async`/`await`)—to analyze library catalog inventory, genre trends, book popularity, and overdue checkouts.

## Features
- **Overall Library Summary**: Calculates total distinct titles, total physical copies, active checkouts, catalog replacement valuation, and average ratings.
- **Genre-Wise LINQ Analytics**: Groups books by genre to report circulation volume, average ratings, and inventory valuation.
- **Popularity Classification via Pattern Matching**: Uses relational and property pattern matching to categorize books (e.g., *Bestseller - High Demand*, *Highly Rated*).
- **High-Demand & Overdue Tracking**: Identifies books with >= 60% utilization and flags overdue member checkouts with exact overdue day counts.
- **Multi-Criteria Catalog Search**: Filters books dynamically by keyword, genre, and minimum rating.
- **Asynchronous Report Export**: Exports formatted analytics summaries to disk using `File.WriteAllTextAsync`.

## Technologies Used
- **.NET 8.0 SDK**
- **C# 12** (`record`, collection expressions, pattern matching, nullable reference types)
- **LINQ** (`System.Linq`) for grouping, filtering, projection, and aggregation
- **Asynchronous Programming** (`Task`, `async`/`await`, `CancellationToken`)

## Folder Structure
```text
Module2-Library-Book-Analytics-System/
├── Data/
│   └── LibrarySeedData.cs              # In-memory sample catalog & borrow records
├── DTOs/
│   ├── GenreAnalyticsDto.cs            # Aggregated genre metrics DTO
│   └── LibrarySummaryDto.cs            # Overall library KPI snapshot DTO
├── Models/
│   ├── Book.cs                         # Immutable Book record model
│   └── BorrowRecord.cs                 # Checkout transaction record model
├── Services/
│   ├── ILibraryAnalyticsService.cs     # Analytics contract
│   └── LibraryAnalyticsService.cs      # LINQ & pattern-matching implementation
├── Program.cs                          # Interactive console menu entry point
├── LibraryBookAnalytics.csproj         # .NET 8 project configuration
├── .gitignore                          # Standard .NET git ignore rules
└── README.md                           # Project documentation
```

## Setup & Execution Instructions
1. Ensure the **.NET 8.0 SDK** is installed on your machine.
2. Open a terminal and navigate to `Module2-Library-Book-Analytics-System`.
3. Build and run the application:
   ```bash
   dotnet build
   dotnet run
   ```
4. Use the interactive console menu (options `1` through `7`) to explore library analytics or export a summary report.
