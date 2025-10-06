using Microsoft.EntityFrameworkCore;
using TtsDatabase.Database.DatabaseModels;

namespace TtsDatabase.Database;

public class TtsDbContext : DbContext
{
    public DbSet<ActiveFilterMessageModel> OpenMessages { get; set; }
    public DbSet<ManagedGuildModel> Guilds { get; set; }
    public DbSet<WatcherEditPermissionModel> Permissions { get; set; }
    public DbSet<WatchFilterModel> Filters { get; set; }
    
    public TtsDbContext(DbContextOptions options) : base(options)
    { }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=TtsWatcherDiscordBot.db");
        base.OnConfiguring(optionsBuilder);
    }
    
    public Task<ManagedGuildModel> FirstGuild(ulong guildId) => Guilds.FirstAsync(g => g.GuildId == guildId);
} 
