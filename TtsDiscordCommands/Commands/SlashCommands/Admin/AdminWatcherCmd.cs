using Discord;
using Discord.WebSocket;
using TtsDatabase.Database.DatabaseModels;
using TtsDatabase.Services;
using TtsDiscordCommands.Commands.Base;

namespace TtsDiscordCommands.Commands.SlashCommands.Admin;

public partial class AdminWatcherCmd : BaseSlashCommand
{
    public const string CommandId = "admin_watcher";

    private readonly DbService _dbService;
    
    public AdminWatcherCmd(DbService dbService) : base(CommandId, PermissionLevel.Admin)
    {
        _dbService = dbService;
    }

    public override SlashCommandProperties GetCommand()
    {
        var builder = new SlashCommandBuilder()
            .WithName(CommandId)
            .WithDescription("Manage your server watcher instances.");

        return builder.Build();
    }

    public override Task RunCommand(SocketSlashCommand commandArguments)
    {
        var option = commandArguments.Data.Options.FirstOrDefault();
        switch (option?.Name)
        {
            case AdminWatcherCreateId:
                return CreateWatcher(commandArguments, option);
            case AdminWatcherEditId:
                return EditWatcher(commandArguments, option);
            case AdminWatcherDeleteId:
                return DeleteWatcher(commandArguments, option);
        }

        return commandArguments.RespondAsync("Unknown command.", ephemeral: true);
    }
}