using Discord.Rest;
using Discord.WebSocket;
using Microsoft.Extensions.DependencyInjection;
using TtsDiscordCommands.Commands.Base;

namespace TtsDiscordCommands.Manager;

public class DiscordCommandManager
{
    private readonly DiscordSocketClient _client;
    private readonly IServiceProvider _provider;
    private readonly GuildManager _guildManager;

    public static Dictionary<string, IBaseCommand> CommandMap { get; } = new();

    public DiscordCommandManager(DiscordSocketClient client, IServiceProvider provider, GuildManager guildManager)
    {
        _client = client;
        _provider = provider;
        _guildManager = guildManager;

        _client.Ready += ClientOnReady;
        _client.UserCommandExecuted += ClientOnUserCommandExecuted;
        _client.SlashCommandExecuted += ClientOnSlashCommandExecuted;
    }

    public static void RegisterBaseCommand(string key, IBaseCommand command) => CommandMap.Add(key, command);

    private async Task ClientOnReady()
    {
        // await Debug_ResetBotCommands();
        
        foreach (var command in _provider.GetServices<IBaseCommand>())
        {
            await command.Register(_client);
        }
    }

    private Task ClientOnSlashCommandExecuted(SocketSlashCommand command)
    {
        if (CommandMap.TryGetValue(command.CommandName, out IBaseCommand baseCommand))
        {
            return baseCommand.RunObjectCommand(command);
        }

        return Task.CompletedTask;
    }

    private Task ClientOnUserCommandExecuted(SocketUserCommand command)
    {
        if (CommandMap.TryGetValue(command.User.Id.ToString(), out IBaseCommand baseCommand))
        {
            return baseCommand.RunObjectCommand(command);
        }

        return Task.CompletedTask;
    }

    private async Task Debug_ResetBotCommands()
    {
        foreach (var guild in _client.Guilds)
        {
            await guild.DeleteApplicationCommandsAsync();
        }
    }
}