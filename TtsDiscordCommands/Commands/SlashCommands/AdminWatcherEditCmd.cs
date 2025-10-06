using Discord;
using Discord.WebSocket;
using TtsDatabase.Services;
using TtsDiscordCommands.Commands.Base;

namespace TtsDiscordCommands.Commands.SlashCommands;

public class AdminWatcherEditCmd : BaseCommand<SlashCommandProperties, SocketSlashCommand>
{
    public const string CommandId = "admin_watcher_edit";

    private readonly DbService _dbService;

    public AdminWatcherEditCmd(DbService dbService) : base(CommandId)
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