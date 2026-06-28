using System.Globalization;
using System.Xml.Linq;
using HackathonApp.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace HackathonApp.Data.Services;

public delegate void DataImportedHandler(int inserted, int updated, int skipped, TimeSpan duration);

public sealed class ImportService
{
    private readonly HackathonDbContext _db;

    public event DataImportedHandler? DataImported;

    public ImportService(HackathonDbContext db)
    {
        _db = db;
    }

    public async Task<(int Inserted, int Updated, int Skipped)> ImportFromXmlAsync(string xmlPath)
    {
        var start = DateTime.UtcNow;
        var inserted = 0;
        var updated = 0;
        var skipped = 0;

        if (!File.Exists(xmlPath))
        {
            throw new FileNotFoundException("XML input file was not found.", xmlPath);
        }

        var document = XDocument.Load(xmlPath);
        var projectNodes = document.Root?.Elements("Project") ?? Enumerable.Empty<XElement>();
        var newProjects = new List<Project>();
        var importedIds = new HashSet<int>();

        foreach (var node in projectNodes)
        {
            if (!TryReadProject(node, out var importedProject))
            {
                skipped++;
                continue;
            }

            if (!importedIds.Add(importedProject.Id))
            {
                skipped++;
                continue;
            }

            var existingProject = await _db.Projects.FindAsync(importedProject.Id);
            if (existingProject is null)
            {
                newProjects.Add(importedProject);
                continue;
            }

            existingProject.TeamName = importedProject.TeamName;
            existingProject.ProjectName = importedProject.ProjectName;
            existingProject.Category = importedProject.Category;
            existingProject.EventDate = importedProject.EventDate;
            existingProject.Score = importedProject.Score;
            existingProject.Members = importedProject.Members;
            existingProject.Captain = importedProject.Captain;
            updated++;
        }

        if (newProjects.Count > 0)
        {
            await InsertProjectsWithExplicitIdsAsync(newProjects);
            inserted = newProjects.Count;
        }

        if (updated > 0)
        {
            await _db.SaveChangesAsync();
        }

        var duration = DateTime.UtcNow - start;
        DataImported?.Invoke(inserted, updated, skipped, duration);

        return (inserted, updated, skipped);
    }

    private async Task InsertProjectsWithExplicitIdsAsync(IReadOnlyCollection<Project> projects)
    {
        var connection = _db.Database.GetDbConnection();
        await connection.OpenAsync();

        await using var transaction = await _db.Database.BeginTransactionAsync();
        try
        {
            await _db.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT [dbo].[Projects] ON");
            _db.Projects.AddRange(projects);
            await _db.SaveChangesAsync();
            await _db.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT [dbo].[Projects] OFF");
            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
        finally
        {
            await connection.CloseAsync();
        }
    }

    private static bool TryReadProject(XElement node, out Project project)
    {
        project = new Project();

        var idText = node.Element("Id")?.Value;
        var teamName = node.Element("TeamName")?.Value?.Trim();
        var projectName = node.Element("ProjectName")?.Value?.Trim();
        var category = node.Element("Category")?.Value?.Trim();
        var eventDateText = node.Element("EventDate")?.Value;
        var scoreText = node.Element("Score")?.Value;
        var membersText = node.Element("Members")?.Value;
        var captain = node.Element("Captain")?.Value?.Trim();

        var idIsValid = int.TryParse(idText, NumberStyles.Integer, CultureInfo.InvariantCulture, out var id);
        var dateIsValid = DateTime.TryParseExact(
            eventDateText,
            "yyyy-MM-dd",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out var eventDate);
        var scoreIsValid = decimal.TryParse(scoreText, NumberStyles.Number, CultureInfo.InvariantCulture, out var score);
        var membersAreValid = int.TryParse(membersText, NumberStyles.Integer, CultureInfo.InvariantCulture, out var members);

        var valid =
            idIsValid
            && dateIsValid
            && scoreIsValid
            && membersAreValid
            && id > 0
            && !string.IsNullOrWhiteSpace(teamName) && teamName.Length <= 100
            && !string.IsNullOrWhiteSpace(projectName) && projectName.Length <= 120
            && !string.IsNullOrWhiteSpace(category) && category.Length <= 50
            && !string.IsNullOrWhiteSpace(captain) && captain.Length <= 100
            && members is >= 1 and <= 15
            && eventDate.Date <= DateTime.UtcNow.Date
            && score is >= 0m and <= 100m;

        if (!valid)
        {
            return false;
        }

        project = new Project
        {
            Id = id,
            TeamName = teamName!,
            ProjectName = projectName!,
            Category = category!,
            EventDate = eventDate,
            Score = score,
            Members = members,
            Captain = captain!
        };

        return true;
    }
}
