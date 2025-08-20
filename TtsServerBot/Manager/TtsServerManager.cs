using Microsoft.Extensions.Logging;
using TtsServerBot.Data.Steam;
using TtsServerBot.Services;

namespace TtsServerBot.Manager;

/// <summary>
/// Manager, to keep everything running at onces.
/// </summary>
public class TtsServerManager : IDisposable
{
    private readonly CancellationTokenSource _cancelTokenSource = new();
    private readonly SteamService _steamService;
    private readonly DbService _dbService;
    private readonly ILogger<TtsServerManager> _logger;
    private readonly SingleServerManagerFactory _singleFactory;
    private readonly Timer _timer;

    public Dictionary<string, TtsSteamLobbyData> ServersToLookAt { get; } = new();

    /// <summary>
    /// Smaller managers for every single Discord Server that this bot has in use.
    /// Discord_Server_guid -=- Manager.
    /// </summary>
    public Dictionary<string, SingleDiscordServerManager> SingleServerManagers { get; } = new();

    public TtsServerManager(SteamService steamService, DbService dbService, ILogger<TtsServerManager> logger,
        SingleServerManagerFactory singleFactory)
    {
        _steamService = steamService;
        _dbService = dbService;
        _logger = logger;
        _singleFactory = singleFactory;
    }

    public async Task InitializeAsync()
    {
        //TODO Datenbankabfrage machen, um jeden einzelnen Server zu bearbeiten, worauf der Bot derzeitig ist.
        foreach (var server in _dbService.GetAllServers())
            SingleServerManagers[server.ServerId] = _singleFactory.Create(server);

        await StartAsync();
    }

    private async Task StartAsync()
    {
        while (!_cancelTokenSource.Token.IsCancellationRequested)
        {
            var lobbies = await _steamService.RequestMatchMakingLobbies();

            foreach (var singleServer in SingleServerManagers)
                await singleServer.Value.SearchAsync(lobbies);

            await Task.Delay(TimeSpan.FromSeconds(60), _cancelTokenSource.Token);
        }
    }


    public void Dispose()
    {
        _cancelTokenSource.Cancel();
    }
}