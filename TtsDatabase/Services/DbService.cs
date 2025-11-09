using System.Collections.ObjectModel;
using System.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TtsDatabase.Database;
using TtsDatabase.Database.DatabaseModels;

namespace TtsDatabase.Services;

public partial class DbService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly TtsDbContext _context;

    public DbService(IServiceProvider serviceProvider, TtsDbContext context)
    {
        _serviceProvider = serviceProvider;
        _context = context;
    }

    public async Task CreateNewDefaultGuild(ulong guildId, string serverName)
    {
        //Checking if it already exists.
        var guild = await _context.Guilds.FirstOrDefaultAsync(x => x.GuildId == guildId);
        if (guild != null) return;

        guild = new ManagedGuildModel()
        {
            GuildId = guildId,
            ServerName = serverName,
            GuildFilters = new Collection<WatchFilterModel>(),
            GuildPermissions = new Collection<WatcherEditPermissionModel>()
        };
        await _context.Guilds.AddAsync(guild);
        await _context.SaveChangesAsync();
    }

    public Task RemoveGuild(ulong guildId)
    {
        var guildToRemove = _context.Guilds
            .Include(x => x.GuildFilters)
            .Include(x => x.GuildPermissions)
            .First(x => x.GuildId == guildId);
        _context.Guilds.Remove(guildToRemove);

        return _context.SaveChangesAsync();
    }

    public Task<List<ManagedGuildModel>> GetGuilds()
    {
        return _context.Guilds.ToListAsync();
    }



    private TtsDbContext CreateContext() => _serviceProvider.GetRequiredService<TtsDbContext>();
}