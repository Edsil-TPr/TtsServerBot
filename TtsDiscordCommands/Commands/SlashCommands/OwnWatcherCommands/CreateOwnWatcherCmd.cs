using Discord;
using Discord.WebSocket;
using TtsDatabase.Services;
using TtsDiscordCommands.Commands.Base;

namespace TtsDiscordCommands.Commands.SlashCommands.OwnWatcherCommands;

public class CreateOwnWatcherCmd : BaseSlashCommand
{
    public const string CommandId = "create_own_watcher";

    public const string GameName = "game_name";
    public const string HosterSteamId = "steam_id_host";
    public const string ChannelToInteractWith = "channel_interaction_target";
    public const string ChannelMessage = "channel_message";
    public const string UpdatePlayerCount = "update_player_count";

    private readonly DbService _dbService;

    public CreateOwnWatcherCmd(DbService dbService) : base(CommandId)
    {
        _dbService = dbService;
    }

    public override SlashCommandProperties GetCommand()
    {
        throw new NotImplementedException();
    }

    public override Task RunCommand(SocketSlashCommand commandArguments)
    {
        throw new NotImplementedException();
    }
}