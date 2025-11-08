using Discord.WebSocket;
using TtsDatabase.Database.DatabaseModels;

namespace TtsWatcherDiscordBot.Manager;

public partial class DiscordManager
{
    private async Task OnClientReady()
    {
        //Checking if any guild has been added since last time the bot went online.
        Dictionary<ManagedGuildModel, bool> activeGuilds = new();
        var existingGuilds = await _dbService.GetGuilds();

        foreach (var dbGuild in existingGuilds)
            activeGuilds[dbGuild] = false;

        foreach (var discordGuild in _client.Guilds)
        {
            var dbGuild = existingGuilds.FirstOrDefault(x => x.GuildId == discordGuild.Id);
            if (dbGuild != null)
                activeGuilds[dbGuild] = true;

            //A new server has been added since the bot was last online.
            if (dbGuild is null)
                await _dbService.CreateNewDefaultGuild(discordGuild.Id, discordGuild.Name);
        }

        var leftServers = activeGuilds
            .Where(x => !x.Value)
            .Select(x => x.Key);

        //Bot has left these servers since last time online.
        foreach (var leftServer in leftServers)
            await _dbService.RemoveGuild(leftServer.GuildId);
    }

    private Task OnGuildJoin(SocketGuild arg)
    {
        return _dbService.CreateNewDefaultGuild(arg.Id, arg.Name);
    }

    private Task OnGuildLeave(SocketGuild arg)
    {
        return _dbService.RemoveGuild(arg.Id);
    }
}