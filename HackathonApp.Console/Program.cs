using System.Text.Json;
using HackathonApp.Data;
using HackathonApp.Data.Entities;
using HackathonApp.Data.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

internal static class Program
{
    private static async Task Main()
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .Build();

        var connectionString = config.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            Console.WriteLine("Database configuration is missing. Set ConnectionStrings:DefaultConnection in appsettings.json.");
            return;
        }

        var services = new ServiceCollection();
        services.AddLogging(builder => builder.AddConsole());
        services.AddDbContext<HackathonDbContext>(options => options.UseSqlServer(connectionString));
        services.AddScoped<ImportService>();

        await using var provider = services.BuildServiceProvider();

        try
        {
            await EnsureDatabaseAsync(provider);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Database setup failed: {ex.Message}");
            Console.WriteLine("Confirm that SQL Server LocalDB is installed and that the connection string in appsettings.json is valid.");
            return;
        }

        var outputDirectoryName = config["Paths:OutputDir"] ?? "Output";
        var outputDirectory = Path.Combine(AppContext.BaseDirectory, outputDirectoryName);
        Directory.CreateDirectory(outputDirectory);

        while (true)
        {
            Console.WriteLine("\n--- Hackathon Results Management ---");
            Console.WriteLine("1) Import XML data into the database");
            Console.WriteLine("2) Run simple LINQ queries");
            Console.WriteLine("3) Run medium LINQ queries");
            Console.WriteLine("4) Run complex LINQ queries");
            Console.WriteLine("5) Exit");
            Console.Write("Choice: ");

            switch (Console.ReadLine())
            {
                case "1":
                    await ImportXmlAsync(provider, config);
                    break;
                case "2":
                    await RunSafelyAsync(() => RunSimpleQueriesAsync(provider, outputDirectory));
                    break;
                case "3":
                    await RunSafelyAsync(() => RunMediumQueriesAsync(provider, outputDirectory));
                    break;
                case "4":
                    await RunSafelyAsync(() => RunComplexQueriesAsync(provider, outputDirectory));
                    break;
                case "5":
                    return;
                default:
                    Console.WriteLine("Unknown choice. Enter a number from 1 to 5.");
                    break;
            }
        }
    }

    private static async Task EnsureDatabaseAsync(ServiceProvider provider)
    {
        using var scope = provider.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<HackathonDbContext>();
        await db.Database.MigrateAsync();
    }

    private static async Task ImportXmlAsync(ServiceProvider provider, IConfiguration config)
    {
        using var scope = provider.CreateScope();
        var importService = scope.ServiceProvider.GetRequiredService<ImportService>();
        var inputFile = config["Paths:InputXml"] ?? "Data/HackathonResults.xml";
        var xmlPath = Path.Combine(AppContext.BaseDirectory, inputFile);

        importService.DataImported += (inserted, updated, skipped, duration) =>
        {
            Console.WriteLine(
                $"Import completed. Inserted: {inserted}, Updated: {updated}, Skipped: {skipped}, Duration: {duration.TotalSeconds:N2}s");
        };

        try
        {
            await importService.ImportFromXmlAsync(xmlPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Import failed: {ex.Message}");
        }
    }

    private static async Task RunSafelyAsync(Func<Task> action)
    {
        try
        {
            await action();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Operation failed: {ex.Message}");
        }
    }

    private static async Task RunSimpleQueriesAsync(ServiceProvider provider, string outputDirectory)
    {
        using var scope = provider.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<HackathonDbContext>();

        var q1 = await db.Projects.Where(project => project.TeamName == "NeuralNova").ToListAsync();
        SaveJson(outputDirectory, "q01_neuralnova.json", q1);

        var date = new DateTime(2025, 10, 12);
        var q2 = await (from project in db.Projects
                        where project.EventDate == date
                        select project).ToListAsync();
        SaveJson(outputDirectory, "q02_2025-10-12.json", q2);

        var q3 = await db.Projects.Where(project => project.Category == "AI-ML").ToListAsync();
        SaveJson(outputDirectory, "q03_aiml.json", q3);

        var q4 = await db.Projects.Where(project => project.Score > 90m).ToListAsync();
        SaveJson(outputDirectory, "q04_score_gt_90.json", q4);

        var q5 = await db.Projects
            .OrderByDescending(project => project.Score)
            .Take(5)
            .ToListAsync();
        SaveJson(outputDirectory, "q05_top5.json", q5);

        Console.WriteLine("Simple queries completed and exported to Output.");
    }

    private static async Task RunMediumQueriesAsync(ServiceProvider provider, string outputDirectory)
    {
        using var scope = provider.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<HackathonDbContext>();

        var q6 = await db.Projects
            .Where(project => project.EventDate >= new DateTime(2024, 1, 1)
                           && project.EventDate <= new DateTime(2024, 12, 31))
            .ToListAsync();
        SaveJson(outputDirectory, "q06_2024_projects.json", q6);

        var q7 = await db.Projects
            .Where(project => project.Category == "HealthTech" && project.Score > 88m)
            .ToListAsync();
        SaveJson(outputDirectory, "q07_healthtech_gt88.json", q7);

        var q8 = await db.Projects
            .OrderBy(project => project.EventDate)
            .ThenByDescending(project => project.Score)
            .ToListAsync();
        SaveJson(outputDirectory, "q08_sorted_by_date_score.json", q8);

        var q9 = await db.Projects
            .GroupBy(project => project.Category)
            .Select(group => new { Category = group.Key, Count = group.Count() })
            .ToListAsync();
        SaveJson(outputDirectory, "q09_count_per_category.json", q9);

        var q10 = await db.Projects
            .Where(project => project.TeamName == "ByteForge")
            .OrderByDescending(project => project.Score)
            .Take(3)
            .ToListAsync();
        SaveJson(outputDirectory, "q10_top3_byteforge.json", q10);

        Console.WriteLine("Medium queries completed and exported to Output.");
    }

    private static async Task RunComplexQueriesAsync(ServiceProvider provider, string outputDirectory)
    {
        using var scope = provider.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<HackathonDbContext>();

        var q11 = await db.Projects
            .GroupBy(project => project.Category)
            .Select(group => new { Category = group.Key, AverageScore = group.Average(project => project.Score) })
            .ToListAsync();
        SaveJson(outputDirectory, "q11_average_score_per_category.json", q11);

        var q12 = await db.Projects
            .Where(project =>
                (project.Category == "SmartCity" || project.Category == "Energy")
                && project.Score >= db.Projects
                    .Where(candidate => candidate.Category == project.Category)
                    .Average(candidate => candidate.Score))
            .ToListAsync();
        SaveJson(outputDirectory, "q12_smartcity_energy_at_or_above_average.json", q12);

        var q13 = await db.Projects
            .Where(project => project.ProjectName.Contains("AI") && project.Score > 92m)
            .ToListAsync();
        SaveJson(outputDirectory, "q13_project_name_contains_ai_score_gt_92.json", q13);

        var categories = await db.Projects
            .Select(project => project.Category)
            .Distinct()
            .ToListAsync();

        var topProjectsByCategory = new List<Project>();
        foreach (var category in categories)
        {
            var topProjects = await db.Projects
                .Where(project => project.Category == category)
                .OrderByDescending(project => project.Score)
                .ThenBy(project => project.Id)
                .Take(5)
                .ToListAsync();

            topProjectsByCategory.AddRange(topProjects);
        }
        SaveJson(outputDirectory, "q14_top_five_projects_per_category.json", topProjectsByCategory);

        var globalAverage = await db.Projects.AnyAsync()
            ? await db.Projects.AverageAsync(project => project.Score)
            : 0m;

        var q15 = await db.Projects
            .Where(project => project.Members >= 5 && project.Score > globalAverage)
            .ToListAsync();
        SaveJson(outputDirectory, "q15_members_at_least_five_above_global_average.json", q15);

        Console.WriteLine("Complex queries completed and exported to Output.");
    }

    private static void SaveJson<T>(string outputDirectory, string fileName, T data)
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        var filePath = Path.Combine(outputDirectory, fileName);
        File.WriteAllText(filePath, JsonSerializer.Serialize(data, options));
    }
}
