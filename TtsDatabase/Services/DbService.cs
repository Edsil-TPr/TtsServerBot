using System.Collections.ObjectModel;
using System.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TtsDatabase.Database;
using TtsDatabase.Database.DatabaseModels;

namespace TtsDatabase.Services;

public class DbService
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

    public async Task AddUser(ulong userId, ulong guildId, string description, bool isAdmin)
    {
        var guild = await _context.Guilds
            .Include(x => x.GuildPermissions)
            .FirstAsync(x => x.GuildId == guildId);

        var perm = guild.GuildPermissions.FirstOrDefault(x => x.UserId == userId);
        if (perm is null)
        {
            perm = new WatcherEditPermissionModel()
            {
                GuildId = guildId,
                UserId = userId,
                Description = description,
                PermissionLevel = isAdmin ? PermissionLevel.Admin : PermissionLevel.EditOwn
            };

            guild.GuildPermissions.Add(perm);
            await _context.AddAsync(perm);
        }
        else
        {
            //Checking if the permission level has not changed. 
            if ((perm.PermissionLevel == PermissionLevel.Admin) == isAdmin)
                return;

            perm.PermissionLevel = isAdmin ? PermissionLevel.Admin : PermissionLevel.EditOwn;
        }

        await _context.SaveChangesAsync();
    }

    public async Task RemoveUser(ulong userId, ulong guildId)
    {
        var guild = await _context.Guilds
            .Include(x => x.GuildPermissions)
            .FirstAsync(x => x.GuildId == guildId);
        
        var perm = guild.GuildPermissions.FirstOrDefault(x => x.UserId == userId);
        if (perm is null)
            return;

        _context.Permissions.Remove(perm);
        await _context.SaveChangesAsync();
    }

    public async Task AddRole(ulong roleId, ulong guildId, string description, bool isAdmin)
    {
        var guild = await _context.Guilds
            .Include(x => x.GuildPermissions)
            .FirstAsync(x => x.GuildId == guildId);

        var perm = guild.GuildPermissions.FirstOrDefault(x => x.RoleId == roleId);
        if (perm is null)
        {
            perm = new WatcherEditPermissionModel()
            {
                GuildId = guildId,
                RoleId = roleId,
                Description = description,
                PermissionLevel = isAdmin ? PermissionLevel.Admin : PermissionLevel.EditOwn
            };

            guild.GuildPermissions.Add(perm);
            await _context.AddAsync(perm);
        }
        else
        {
            //Checking if the permission level has not changed. 
            if ((perm.PermissionLevel == PermissionLevel.Admin) == isAdmin)
                return;

            perm.PermissionLevel = isAdmin ? PermissionLevel.Admin : PermissionLevel.EditOwn;
        }

        await _context.SaveChangesAsync();
    }

    public async Task RemoveRole(ulong roleId, ulong guildId)
    {
        var guild = await _context.Guilds
            .Include(x => x.GuildPermissions)
            .FirstAsync(x => x.GuildId == guildId);
        
        var perm = guild.GuildPermissions.FirstOrDefault(x => x.RoleId == roleId);
        if (perm is null)
            return;

        _context.Permissions.Remove(perm);
        await _context.SaveChangesAsync();
    }

    public ICollection<WatcherEditPermissionModel> GetGuildPermissions(ulong guildId)
    {
        var guild = _context.Guilds
            .Include(x => x.GuildPermissions)
            .First(x => x.GuildId == guildId);

        return guild.GuildPermissions;
    }

    private TtsDbContext CreateContext() => _serviceProvider.GetRequiredService<TtsDbContext>();
}