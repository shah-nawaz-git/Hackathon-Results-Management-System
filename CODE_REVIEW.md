# Code Review and Local Test Checklist

## What was found and corrected

1. The original project did not create or migrate the database at application startup. The application now calls `Database.MigrateAsync()` and shows a readable error if LocalDB is unavailable.
2. The original XML score parser depended on the computer's regional settings. XML scores use a period as the decimal separator, so parsing now uses `CultureInfo.InvariantCulture`.
3. The original console app resolved a scoped import service from the root dependency container. Import and query operations now use a separate service scope.
4. XML and configuration paths now resolve from the application directory instead of the current working directory.
5. Query operations now show a readable error rather than terminating the program on a database problem.
6. Duplicate XML IDs are now skipped during a single import run.
7. Build output, Visual Studio workspace files, and generated JSON files are excluded through `.gitignore`.
8. The original archive included `.vs`, `bin`, and `obj` folders. They were removed from this GitHub-ready package.

## What could not be executed here

This environment does not have the .NET SDK or SQL Server LocalDB. The code was reviewed statically, but a real build and run still must be completed on a Windows machine with .NET 9 SDK and SQL Server LocalDB installed.

## Required local verification

Run these commands from the repository root:

```bash
dotnet restore
dotnet build
dotnet ef database update --project HackathonApp.Data --startup-project HackathonApp.Console
dotnet run --project HackathonApp.Console
```

Then verify:

1. Choose option `1`. Expected result: 20 inserted records, 0 updated, 0 skipped.
2. Choose option `1` again. Expected result: 0 inserted, 20 updated, 0 skipped.
3. Choose options `2`, `3`, and `4`. Expected result: 15 JSON files inside `HackathonApp.Console/Output/`.
4. Open `q05_top5.json` and confirm it contains five highest-scoring projects.
5. Open `q11_average_score_per_category.json` and confirm it contains category averages.

If `dotnet build` or database migration fails, send the full error text before changing random settings.
