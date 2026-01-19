using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using ResourceManagement.Shared;

namespace ResourceManagement.API.Data
{
    // To jest klasa tylko dla narzędzia "dotnet ef". 
    // Dzięki niej terminal wie, jak się połączyć z bazą bez uruchamiania całej aplikacji.
    public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();

            // Tutaj wklej dokładnie ten sam Connection String co w appsettings.json
            var connectionString = "Server=127.0.0.1,1433;Database=ResourceDB;User Id=sa;Password=TwojeSilneHaslo123!;TrustServerCertificate=True;";

            optionsBuilder.UseSqlServer(connectionString);

            return new AppDbContext(optionsBuilder.Options);
        }
    }
}