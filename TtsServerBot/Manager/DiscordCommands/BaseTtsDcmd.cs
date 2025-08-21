using Discord;
using Discord.WebSocket;

namespace TtsWatcherDiscordBot.Manager.DiscordCommands;

public abstract class BaseTtsDcmd : SlashCommandBuilder
{
    public abstract string CommandName { get; }

    public virtual bool TryDoCommand(SocketSlashCommand cmd)
    {
        return false;
    }

    protected abstract Task HandleCommandAsync(SocketSlashCommand cmd);
}