using Discord;
using Discord.WebSocket;
using TtsDatabase.Services;
using TtsDiscordCommands.Commands.Base;

namespace TtsDiscordCommands.Commands.SlashCommands;

public class OwnWatcherEditCmd : BaseCommand<SlashCommandProperties, SocketSlashCommand>
{
    public const string CommandId = "self_watcher_edit";
    
    private readonly DbService _dbService; 
    
    public OwnWatcherEditCmd(DbService dbService) : base(CommandId)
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