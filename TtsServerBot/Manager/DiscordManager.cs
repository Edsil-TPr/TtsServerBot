using Discord;
using Discord.WebSocket;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TtsDiscordCommands.Manager;
using TtsWatcherDiscordBot.Data;
using TtsWatcherDiscordBot.Services.Discord;

namespace TtsWatcherDiscordBot.Manager;

public class DiscordManager : IStartManager, IDisposable
{
    private readonly ILogger<DiscordManager> _logger;
    private readonly DiscordSocketClient _client;
    private readonly DiscordCommandManager _commandManager;

    public DiscordManager(ILogger<DiscordManager> logger, DiscordSocketClient client, DiscordCommandManager commandManager)
    {
        _logger = logger;
        _client = client;
        _commandManager = commandManager;
        _client.UserCommandExecuted += ClientOnUserCommandExecuted;
    }

    public void Dispose()
    {
        _client.Dispose();
    }

    public async Task StartAsync(object discordToken)
    {
        await _client.LoginAsync(TokenType.Bot, (string)discordToken);
        await _client.StartAsync();

        
        _logger.LogInformation("Connected to discord");
    }

    public Task StartAsync()
    {
        throw new NotImplementedException();
    }

    private Task ClientOnUserCommandExecuted(SocketUserCommand arg)
    {
        return Task.CompletedTask;
    }
}