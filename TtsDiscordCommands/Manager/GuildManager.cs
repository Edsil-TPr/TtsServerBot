using Discord.WebSocket;
using TtsDatabase.Database.DatabaseModels;
using TtsDatabase.Services;

namespace TtsDiscordCommands.Manager;

public class GuildManager
{
    private readonly DiscordSocketClient _client;
    private readonly DbService _dbService;

    internal static GuildManager Instance { get; private set; }

    public GuildManager(DiscordSocketClient client, DbService dbService)
    {
        _client = client;
        _dbService = dbService;
        Instance = this;
    }

    public bool CheckGuildPermission(SocketInteraction interaction, PermissionLevel minPermissionLevel)
    {
        int intMinPermissionLevel = (int)minPermissionLevel;
        if (intMinPermissionLevel <= (int)PermissionLevel.None)
            return true;

        var guild = _client.GetGuild(interaction.GuildId ?? throw new NullReferenceException("No GuildId!"));
        var guildUser = guild.GetUser(interaction.User.Id);

        if (guildUser.GuildPermissions.Administrator)
            return true;
        
        //There is most likely a better way to handle permissions with discord roles ...
        var dbPermissions = _dbService.GetGuildPermissions(guild.Id);

        foreach (var perm in dbPermissions)
        {
            if (perm.UserId != 0)
            {
                if (guildUser.Id == perm.UserId)
                {
                    if ((int)perm.PermissionLevel >= intMinPermissionLevel)
                        return true;
                }
            }
            else
            {
                if (guildUser.Roles.Any(x => x.Id == perm.RoleId))
                    if ((int)perm.PermissionLevel >= intMinPermissionLevel)
                        return true;
            }
        }

        return false;
    }
}