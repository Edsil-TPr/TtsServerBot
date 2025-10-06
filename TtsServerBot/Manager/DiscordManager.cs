using Discord;
using Discord.WebSocket;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TtsDatabase.Services;
using TtsDiscordCommands.Commands.Base;
using TtsDiscordCommands.Manager;
using TtsWatcherDiscordBot.Data;
using TtsWatcherDiscordBot.Services.Discord;

namespace TtsWatcherDiscordBot.Manager;

public partial class DiscordManager : IStartManager, IDisposable
{
    private readonly ILogger<DiscordManager> _logger;
    private readonly DiscordSocketClient _client;
    private readonly DiscordCommandManager _commandManager;
    private readonly DbService _dbService;

    public DiscordManager(ILogger<DiscordManager> logger, DiscordSocketClient client, DiscordCommandManager commandManager,
        DbService dbService)
    {
        _logger = logger;
        _client = client;
        _commandManager = commandManager;
        _dbService = dbService;
    }

    public void Dispose()
    {
        _client.Dispose();
    }

    public async Task StartAsync(object discordToken)
    {
        _client.GuildAvailable += OnGuildJoin;
        _client.GuildUnavailable += OnGuildLeave;
        _client.Ready += OnClientReady;
        
        await _client.LoginAsync(TokenType.Bot, (string)discordToken);
        await _client.StartAsync();
        
        _logger.LogInformation("Connected to discord");
    }

    private Task ClientOnUserCommandExecuted(SocketUserCommand arg)
    {
        return Task.CompletedTask;
    }
}