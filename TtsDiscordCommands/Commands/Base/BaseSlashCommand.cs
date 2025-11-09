using Discord;
using Discord.WebSocket;
using TtsDatabase.Database.DatabaseModels;

namespace TtsDiscordCommands.Commands.Base;

public abstract class BaseSlashCommand : BaseCommand<SlashCommandProperties, SocketSlashCommand>
{
    protected BaseSlashCommand(string commandName, PermissionLevel permissionRequired = PermissionLevel.None)
        : base(commandName, permissionRequired)
    {
    }
}