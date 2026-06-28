# Hackathon Results Management System

A C#/.NET console application for importing, validating, querying, and exporting hackathon project results. The application uses Entity Framework Core and SQL Server to store XML input data, run 15 LINQ queries, and save query results as formatted JSON files.

## Why this project

The project demonstrates a complete data workflow: source data is read from XML, validated before import, stored in a relational database, queried through LINQ, and exported for further use. It was built to practice clean separation between console UI, data access, validation, and reporting.

## Features

- Imports hackathon project results from XML into SQL Server.
- Validates required fields, text lengths, team size, score ranges, dates, and duplicate IDs.
- Uses upsert behavior: new records are inserted and existing records are updated by ID.
- Raises an event after each import with inserted, updated, skipped, and duration statistics.
- Runs 15 LINQ queries ranging from filtering and sorting to grouping, averages, and correlated subqueries.
- Exports every query result to an indented JSON file.
- Creates and updates the database schema automatically through EF Core migrations.

## Tech stack

- C#
- .NET 9
- Entity Framework Core 9
- SQL Server LocalDB
- LINQ
- XML with LINQ to XML
- JSON with System.Text.Json
- Microsoft.Extensions.DependencyInjection
- Microsoft.Extensions.Configuration

## Project structure

```text
Hackathon-Results-Management-System/
├── HackathonApp.Console/        Console UI, configuration, XML data, JSON export
├── HackathonApp.Data/           EF Core context, entity model, migrations, import service
├── HackathonResultsManagement.sln
├── README.md
├── .gitignore
└── appsettings.example.json
```

## Prerequisites

- Windows 10 or 11
- .NET 9 SDK
- SQL Server LocalDB, usually installed with Visual Studio Community and the Data Storage and Processing workload
- Visual Studio 2022 Community or the .NET CLI

## Setup and run

1. Clone the repository.

   ```bash
   git clone https://github.com/YOUR-USERNAME/hackathon-results-management-system.git
   cd hackathon-results-management-system
   ```

2. Confirm the connection string in `HackathonApp.Console/appsettings.json`. The default uses SQL Server LocalDB.

3. Restore dependencies and build the solution.

   ```bash
   dotnet restore
   dotnet build
   ```

4. Install the EF Core command-line tool once, if it is not already installed.

   ```bash
   dotnet tool install --global dotnet-ef --version 9.0.10
   ```

5. Create or update the database.

   ```bash
   dotnet ef database update --project HackathonApp.Data --startup-project HackathonApp.Console
   ```

6. Run the application.

   ```bash
   dotnet run --project HackathonApp.Console
   ```

7. Select option `1` to import the XML data. Then select options `2`, `3`, and `4` to run the LINQ query groups.

Generated JSON files appear in `HackathonApp.Console/Output/`.

## Database model

The `Project` entity contains:

- `Id`
- `TeamName`
- `ProjectName`
- `Category`
- `EventDate`
- `Score`
- `Members`
- `Captain`

## Query groups

| Group | Coverage |
| --- | --- |
| Simple | Team filtering, date filtering, category filtering, score thresholds, top results |
| Medium | Date ranges, compound filters, sorting, grouping, limited result sets |
| Complex | Category averages, correlated subqueries, string filtering, top results by category, global-average comparison |

## Sample workflow

1. XML input contains project result records.
2. The import service validates each record.
3. Valid records are inserted or updated in SQL Server.
4. LINQ queries retrieve and transform the stored data.
5. Results are exported as readable JSON files.

## Notes

- The included `appsettings.json` uses a local development connection string. Do not commit passwords or production connection strings.
- The project intentionally stores explicit XML IDs. For new records, the import service temporarily enables SQL Server `IDENTITY_INSERT` inside a transaction.
- `bin`, `obj`, `.vs`, and generated output files are excluded from Git through `.gitignore`.

## Author

Shah Nawaz  
Computer Science Engineering student, Óbuda University
