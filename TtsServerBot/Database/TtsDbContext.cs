using Microsoft.EntityFrameworkCore;

namespace TtsWatcherDiscordBot.Database;

public class TtsDbContext : DbContext
{
    public TtsDbContext(DbContextOptions options) : base(options)
    {
        
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=TtsWatcherDiscordBot.db");
        base.OnConfiguring(optionsBuilder);
    }
}