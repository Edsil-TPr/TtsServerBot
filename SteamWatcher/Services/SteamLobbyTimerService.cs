using SteamWatcher.SteamData;

namespace SteamWatcher.Services;

public class SteamLobbyTimerService : IDisposable
{
    private readonly SteamService _steamService;
    private readonly CancellationTokenSource _cancelTokenSource;
    private SteamWatcherData.OnLobbyDataReceived? OnLobbyDataReceived = null;
    
    public SteamLobbyTimerService(SteamService steamService, CancellationTokenSource cts)
    {
        _steamService = steamService;
        _cancelTokenSource = cts;
    }

    public void Init(SteamWatcherData data)
    {
        OnLobbyDataReceived = data._onLobbyDataReceived;
        _steamService.Initialize();
    }

    /// <summary>
    /// Starts an infinite loop requesting <see cref="SteamService.RequestMatchMakingLobbiesAsync"/>,
    /// and calling <see cref="OnLobbyDataReceived"/>. 
    /// </summary>
    public async Task StartAsync()
    {
        while (!_cancelTokenSource.Token.IsCancellationRequested)
        {
            var lobbies = await _steamService.RequestMatchMakingLobbiesAsync();
            await OnLobbyDataReceived!(lobbies);

            await Task.Delay(TimeSpan.FromSeconds(60), _cancelTokenSource.Token);
        }
    }

    public void Dispose()
    {
        _cancelTokenSource.Dispose();
    }
}