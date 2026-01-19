using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using ResourceManagement.Shared;
using Shared;

namespace ResourceManagement.API.Data
{
    // Ta klasa to nasze "okno" na bazę danych
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // Tabela w bazie danych odpowiadająca klasie Resource
        public DbSet<Resource> Resources { get; set; }

        // Tabela w bazie danych odpowiadająca klasie User
        public DbSet<User> Users { get; set; }
    }
}