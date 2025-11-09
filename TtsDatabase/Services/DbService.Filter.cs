using Microsoft.EntityFrameworkCore;
using TtsDatabase.Database.DatabaseModels;

namespace TtsDatabase.Services;

//Part of the database service containing methods for managing filter interactions.
public partial class DbService
{
    /// <summary>
    /// Tries to creates a new <see cref="WatchFilterModel"/> with the given parameters. <br/>
    /// Fails when a model already exists with the same GuildId and UserId.
    /// </summary>
    /// <returns>If a new <see cref="WatchFilterModel"/> database entry has been created.</returns>
    public async Task<bool> TryCreateOwnWatcher(ulong guildId, ulong userId, string adminId,
        string gameName, ulong channelId, string message, string steamId, bool updatePlayerCount)
    {
        //Each discord account should only have one watcher per guild.
        if (await _context.Filters.AnyAsync(model => model.GuildId == guildId && model.ManagedByUserId == userId))
            return false;

        var watcher = new WatchFilterModel()
        {
            GuildId = guildId,
            ManagedByUserId = userId,
            AdminId = adminId,
            Message = message,
            SearchGameText = gameName,
            SearchHostSteamId = steamId,
            TextChatId = channelId,
            TrackingPlayerCount = updatePlayerCount
        };

        await _context.Filters.AddAsync(watcher);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> TryEditWatchFilterModel(ulong guildId, ulong userId,
        string? gameName,
        ulong? channelId,
        string? message,
        string? steamId,
        bool? updatePlayerCount)
    {
        var existingModel =
            await _context.Filters.FirstOrDefaultAsync(model =>
                model.GuildId == guildId && model.ManagedByUserId == userId);

        if (existingModel is null)
            return false;

        existingModel.Message = message ?? existingModel.Message;
        existingModel.SearchGameText = gameName ?? existingModel.SearchGameText;
        existingModel.SearchHostSteamId = steamId ?? existingModel.SearchHostSteamId;
        existingModel.TextChatId = channelId ?? existingModel.TextChatId;
        existingModel.TrackingPlayerCount = updatePlayerCount ?? existingModel.TrackingPlayerCount;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> TryDeleteOwnWatcher(ulong guildId, ulong userId)
    {
        var existingModel =
            await _context.Filters.FirstOrDefaultAsync(model =>
                model.GuildId == guildId && model.ManagedByUserId == userId);

        if (existingModel is null)
            return false;

        _context.Filters.Remove(existingModel);
        await _context.SaveChangesAsync();
        return true;
    }

    public Task<WatchFilterModel> GetSingleWatchFilter(ulong guildId, ulong? userId = null, string? adminId = null)
    {
        return _context.Filters.FirstOrDefaultAsync(model
            => model.GuildId == guildId
               // we are searching either for an user id or an admin id.
               && ((userId != null && model.ManagedByUserId == userId) || (adminId != null && model.AdminId == adminId)));
    }

    public Task<List<WatchFilterModel>> GetWatchFilters(ulong guildId, bool? onlyUserFilters, bool? onlyAdminFilters)
    {
        return _context.Filters.Where(model 
            => model.GuildId == guildId
            //Checking either if 
            && (onlyUserFilters == true && model.ManagedByUserId != 0) || (onlyAdminFilters == true && model.AdminId != "")).ToListAsync();
    }
}