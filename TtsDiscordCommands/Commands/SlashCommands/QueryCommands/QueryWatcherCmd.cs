using Discord;
using Discord.WebSocket;
using TtsDatabase.Database.DatabaseModels;
using TtsDatabase.Services;
using TtsDiscordCommands.Commands.Base;

namespace TtsDiscordCommands.Commands.SlashCommands.QueryCommands;

public partial class QueryWatcherCmd : BaseSlashCommand
{
    public const string CommandId = "query_watcher";

    private readonly DbService _dbService;
    private readonly DiscordSocketClient _client;

    public QueryWatcherCmd(DbService dbService, DiscordSocketClient client) : base(CommandId, PermissionLevel.None)
    {
        _dbService = dbService;
        _client = client;
    }

    public override SlashCommandProperties GetCommand()
    {
        var builder = new SlashCommandBuilder()
            .WithName(CommandId)
            .WithDescription("query the servers watchers.")
            .AddOption(GetOneOption)
            .AddOption(GetListOption);

        return builder.Build();
    }

    public override Task RunCommand(SocketSlashCommand commandArguments)
    {
        //TODO Change the permission requirement, for different use cases.

        var option = commandArguments.Data.Options.FirstOrDefault();

        switch (option?.Name)
        {
            case GetOneId:
                return QueryOne(commandArguments, option);
            case GetListId:
                return QueryList(commandArguments, option);
            
        }

        return commandArguments.RespondAsync("Invalid sub command", ephemeral: true);
    }
}