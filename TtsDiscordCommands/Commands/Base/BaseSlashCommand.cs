using Discord;
using Discord.WebSocket;

namespace TtsDiscordCommands.Commands.Base;

public abstract class BaseSlashCommand : BaseCommand<SlashCommandProperties, SocketSlashCommand>
{
    protected BaseSlashCommand(string commandName) : base(commandName)
    {
    }
}