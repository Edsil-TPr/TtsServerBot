using Discord;
using Discord.WebSocket;

namespace TtsDiscordCommands.Commands.SlashCommands.OwnWatcherCommands;

//SubCommand of the "own watcher command" to delete your own users watcher.
public partial class OwnWatcherCmd
{
    public const string OwnWatcherDeleteId = "delete";

    private SlashCommandOptionBuilder DeleteOption => new SlashCommandOptionBuilder()
        .WithName(OwnWatcherDeleteId)
        .WithDescription("Delete your users watcher.")
        .WithType(ApplicationCommandOptionType.SubCommand);
    
    private async Task DeleteWatcher(SocketSlashCommand commandArguments)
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