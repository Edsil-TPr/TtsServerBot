using Discord;
using Discord.WebSocket;

namespace TtsDiscordCommands.Commands.Base;

public abstract class BaseCommand<TCommand> : IBaseCommand
    where TCommand : ApplicationCommandProperties
{
    public static readonly Dictionary<string, BaseCommand<TCommand>> CommandMap = new();

    public BaseCommand(string commandName)
    {
        CommandMap[commandName] = this;
    }

    public abstract TCommand GetCommand();
    public abstract Task RunSlashCommandAsync(SocketSlashCommand command);

    public virtual async Task Register(DiscordSocketClient client)
    {
        foreach (var guild in client.Guilds)
        {
            await guild.CreateApplicationCommandAsync(GetCommand());
        }
    }
}

internal interface IBaseCommand
{
    Task Register(DiscordSocketClient client);
}