using Microsoft.EntityFrameworkCore;

namespace TtsServerBot.Database;

public class TtsDbContext : DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=TtsServerBot.db");
        base.OnConfiguring(optionsBuilder);
    }
}