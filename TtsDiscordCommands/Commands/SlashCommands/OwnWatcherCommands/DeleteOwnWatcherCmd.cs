using Discord;
using Discord.WebSocket;
using TtsDatabase.Database.DatabaseModels;
using TtsDatabase.Services;
using TtsDiscordCommands.Commands.Base;

namespace TtsDiscordCommands.Commands.SlashCommands.OwnWatcherCommands;

public class DeleteOwnWatcherCmd : BaseSlashCommand
{
    public const string CommandId = "delete_own_watcher";

    private readonly DbService _dbService;

    public DeleteOwnWatcherCmd(DbService dbService) : base(CommandId, PermissionLevel.EditOwn)
    {
        _dbService = dbService;
    }

    public override SlashCommandProperties GetCommand()
    {
        var builder = new SlashCommandBuilder()
            .WithName(CommandId)
            .WithDescription("Delete your own watcher.");

        return builder.Build();
    }

    public override async Task RunCommand(SocketSlashCommand commandArguments)
    {
        //TODO Maybe add some extra response where the user actually has to press a button to remove their command.

        var guildId = commandArguments.GuildId ?? throw new NullReferenceException("GuildId is null");
        var userId = commandArguments.User?.Id ?? throw new NullReferenceException("User is null");

        if (!await _dbService.TryDeleteOwnWatcher(guildId, userId))
        {
            await commandArguments.RespondAsync($"You don't have any watcher on this server.", ephemeral: true);
            return;
        }

        await commandArguments.RespondAsync("You have successfully deleted your watcher.", ephemeral: true);
    }
}