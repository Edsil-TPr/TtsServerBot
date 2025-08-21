using System.Collections.ObjectModel;
using System.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TtsDatabase.Database;
using TtsDatabase.Database.DatabaseModels;

namespace TtsDatabase.Services;

public class DbService
{
    private readonly ServiceProvider _serviceProvider;
    private readonly TtsDbContext _context;

    public DbService(ServiceProvider serviceProvider, TtsDbContext context)
    {
        _serviceProvider = serviceProvider;
        _context = context;
    }

    public async Task CreateDefaultGuild(ulong guildId)
    {
        var guild = await _context.Guilds.FirstOrDefaultAsync(x => x.GuildId == guildId);
        if (guild != null) return;

        guild = new ManagedGuildModel()
        {
            GuildId = guildId,
            GuildFilters = new Collection<WatchFilterModel>(),
            GuildPermissions = new Collection<WatcherEditPermissionModel>()
        };
        await _context.Guilds.AddAsync(guild);
        await _context.SaveChangesAsync();
    }
    
    public async Task AddUser(ulong userId, ulong guildId)
    {
        var guild = await _context.Guilds.FirstOrDefaultAsync(x => x.GuildId == guildId);
        
    }
    
    private TtsDbContext CreateContext() => _serviceProvider.GetRequiredService<TtsDbContext>();
}