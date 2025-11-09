using Discord;
using Discord.WebSocket;
using TtsDatabase.Database.DatabaseModels;
using TtsDiscordCommands.Commands.Base;

namespace TtsDiscordCommands.Commands.SlashCommands.Admin;

public class AdminWatcherCmd : BaseSlashCommand
{
    public const string CommandId = "admin_watcher";

    public AdminWatcherCmd() : base(CommandId, PermissionLevel.Admin)
    {
    }

    public override SlashCommandProperties GetCommand()
    {
        var builder = new SlashCommandBuilder()
            .WithName(CommandId)
            .WithDescription("test");

        return builder.Build();
    }

    public override Task RunCommand(SocketSlashCommand commandArguments)
    {
        return Task.CompletedTask;
    }
}