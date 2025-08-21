using Microsoft.Extensions.Logging;
using TtsWatcherDiscordBot.Data.Steam;
using TtsWatcherDiscordBot.Services;

namespace TtsWatcherDiscordBot.Manager;

/// <summary>
/// Manager, to keep everything running at onces.
/// </summary>
public class MainManager : IDisposable
{
    private readonly CancellationTokenSource _cancelTokenSource = new();
    private readonly DbService _dbService;
    private readonly ILogger<MainManager> _logger;
    private readonly SingleServerManagerFactory _singleFactory;

    /// <summary>
    /// Smaller managers for every single Discord Server that this bot has in use.
    /// Discord_Server_guid -=- Manager.
    /// </summary>
    public Dictionary<string, SingleDiscordServerManager> SingleServerManagers { get; } = new();

    public MainManager(DbService dbService, ILogger<MainManager> logger,
        SingleServerManagerFactory singleFactory)
    {
        _dbService = dbService;
        _logger = logger;
        _singleFactory = singleFactory;
    }

    public void Dispose()
    {
        _cancelTokenSource.Cancel();
    }
}