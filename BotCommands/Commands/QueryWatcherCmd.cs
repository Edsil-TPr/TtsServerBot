using NetCord.Services.ApplicationCommands;
using TtsDatabase.Services;

namespace BotCommands.Commands;

[SlashCommand("query_watcher", "")]
public class QueryWatcherCmd : ApplicationCommandModule<ApplicationCommandContext>
{
    private readonly DbService _dbService;
    
    public QueryWatcherCmd(DbService dbService)
    {
        _dbService = dbService;
    }

    [SubSlashCommand("create", "")]
    public Task Create()
    {
        return Task.CompletedTask;
    }
}