using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace HackathonApp.Data
{
    // EF tools will find this automatically and use it to create the DbContext at design time
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<HackathonDbContext>
    {
        public HackathonDbContext CreateDbContext(string[] args)
        {
            // The current directory when running dotnet ef should be the startup project's folder,
            // which usually contains appsettings.json. If not, the default connection string below is used.
            var basePath = Directory.GetCurrentDirectory();

            var config = new ConfigurationBuilder()
                .SetBasePath(basePath)
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: false)
                .AddEnvironmentVariables()
                .Build();

            var connectionString = config.GetConnectionString("DefaultConnection")
                                   ?? "Server=(localdb)\\MSSQLLocalDB;Database=HackathonDB;Trusted_Connection=True;";

            var optionsBuilder = new DbContextOptionsBuilder<HackathonDbContext>();
            optionsBuilder.UseSqlServer(connectionString);

            return new HackathonDbContext(optionsBuilder.Options);
        }
    }
}
