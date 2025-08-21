using Discord;
using Discord.WebSocket;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TtsWatcherDiscordBot.Data;
using TtsWatcherDiscordBot.Services.Discord;

namespace TtsWatcherDiscordBot.Manager;

public class DiscordManager
{
    private readonly ILogger<DiscordManager> _logger;
    private readonly DiscordSocketClient _client;

    public DiscordManager(ILogger<DiscordManager> logger, DiscordSocketClient client)
    {
        _logger = logger;
        _client = client;
        _client.UserCommandExecuted += ClientOnUserCommandExecuted;
    }

    public async Task StartAsync(string discordToken)
    {
        await _client.LoginAsync(TokenType.Bot, discordToken);
        await _client.StartAsync();

        
        _logger.LogInformation("Connected to discord");
    }

    private Task ClientOnUserCommandExecuted(SocketUserCommand arg)
    {
        return Task.CompletedTask;
    }
}