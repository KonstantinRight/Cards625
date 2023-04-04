using Microsoft.EntityFrameworkCore;

using Cards625.Core.Models;

namespace Cards625.Core.Database;
public class CardsContext : DbContext
{
    private string dbPath;
    public CardsContext()
    {
        dbPath = Path.Join(AppDomain.CurrentDomain.BaseDirectory, "cards625.db");
    }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite($"Data Source={dbPath}");
    }

    public DbSet<Card> Cards { get; set; }
    public DbSet<Category> Categories { get; set; }
}
