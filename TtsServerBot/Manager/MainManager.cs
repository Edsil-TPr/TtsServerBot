using Microsoft.Extensions.Logging;
using TtsWatcherDiscordBot.Services;

namespace TtsWatcherDiscordBot.Manager;

/// <summary>
/// Manager, to keep everything running at onces.
/// </summary>
public class MainManager : IDisposable
{
    private readonly CancellationTokenSource _cancelTokenSource = new();
    private readonly ILogger<MainManager> _logger;

    /// <summary>
    /// Smaller managers for every single Discord Server that this bot has in use.
    /// Discord_Server_guid -=- Manager.
    /// </summary>

    public MainManager(ILogger<MainManager> logger)
    {
        _logger = logger;
    }

    public void Dispose()
    {
        _cancelTokenSource.Cancel();
    }
}