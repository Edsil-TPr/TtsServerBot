using Discord;
using Discord.WebSocket;

namespace TtsDiscordCommands.Commands.SlashCommands.Admin;

//SubCommand of the "admin watcher command" to delete a watcher with an unique id or from an user.
public partial class AdminWatcherCmd
{
    public const string AdminWatcherDeleteId = "delete";

    public const string DeleteFromUser = "from_user";
    public const string DeleteFromAdminId = "from_unique_name";

    public SlashCommandOptionBuilder DeleteOptions => new SlashCommandOptionBuilder()
        .WithName(AdminWatcherDeleteId)
        .WithDescription("Delete a watcher active on the server.")
        .WithType(ApplicationCommandOptionType.SubCommand)
        .AddOption(new SlashCommandOptionBuilder()
            .WithName(DeleteFromUser)
            .WithDescription("The user owning the watcher.")
            .WithRequired(false)
            .WithType(ApplicationCommandOptionType.User))
        .AddOption(new SlashCommandOptionBuilder()
            .WithName(DeleteFromAdminId)
            .WithDescription("The watchers unique name.")
            .WithRequired(false)
            .WithType(ApplicationCommandOptionType.String));

    public Task DeleteWatcher(SocketSlashCommand commandArguments, SocketSlashCommandDataOption optionData)
    {
        return Task.CompletedTask;
    }

    private void ReadDeleteOption(SocketSlashCommandDataOption optionData,
        out string? adminId, out string? userId)
    {
        adminId = null;
        userId = null;
    }
}