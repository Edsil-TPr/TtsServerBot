using Microsoft.EntityFrameworkCore;
using TtsDatabase.Database.DatabaseModels;

namespace TtsDatabase.Services;

//Part of the database service containing methods for managing permission interactions.
public partial class DbService
{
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
}