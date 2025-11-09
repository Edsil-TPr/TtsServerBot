using Discord;
using Discord.WebSocket;
using TtsDatabase.Database.DatabaseModels;
using TtsDatabase.Services;
using TtsDiscordCommands.Commands.Base;

namespace TtsDiscordCommands.Commands.SlashCommands.OwnWatcherCommands;

public partial class OwnWatcherCmd : BaseSlashCommand
{
    public const string CommandId = "own_watcher";

    private readonly DbService _dbService;

    public OwnWatcherCmd(DbService dbService) : base(CommandId, PermissionLevel.EditOwn)
    {
        _dbService = dbService;
    }

    public override SlashCommandProperties GetCommand()
    {
        var builder = new SlashCommandBuilder()
            .WithName(CommandId)
            .WithDescription("Manage your users linked watcher.")
            .AddOption(CreateOption)
            .AddOption(EditOption)
            .AddOption(DeleteOption);

        return builder.Build();
    }

    public override Task RunCommand(SocketSlashCommand commandArguments)
    {
        var option = commandArguments.Data.Options.FirstOrDefault();
        switch (option?.Name)
        {
            case OwnWatcherCreateId:
                return CreateWatcher(commandArguments, option);
            case OwnWatcherEditId:
                return EditWatcher(commandArguments, option);
            case OwnWatcherDeleteId:
                return DeleteWatcher(commandArguments);
        }

        return commandArguments.RespondAsync("Unknown command.", ephemeral: true);
    }
}