using Microsoft.Extensions.Logging;
using SteamWatcher.SteamData;
using Steamworks;
using Steamworks.Data;

namespace SteamWatcher.Services;

public class SteamService : IDisposable
{
    private readonly ILogger<SteamService> _logger;
    private bool _skippedServers = false;
    private IReadOnlyList<TtsSteamLobbyData> _lobbyData = new List<TtsSteamLobbyData>();


    /// <summary>
    /// Gets the time, when <see cref="LobbyData"/> has been set.
    /// </summary>
    public DateTime QueryTime { get; private set; } = DateTime.Now;

    public IReadOnlyList<TtsSteamLobbyData> LobbyData
    {
        get => _lobbyData;
        set
        {
            _lobbyData = value;
            QueryTime = DateTime.Now;
        }
    }

    public SteamService(ILogger<SteamService> logger)
    {
        if (SteamClient.IsValid)
            throw new Exception("Steam service is already running.");

        _logger = logger;
    }

    /// <summary>
    /// Starts the local SteamClient.
    /// </summary>
    internal void Initialize()
    {
        SteamClient.Init(286160, true);
        _logger.LogInformation("Steam service initialized.");
    }

    /// <summary>
    /// Queries the Matchmaking lobby data of TableTop Simulator and returns up to 100 lobbies that are currently open and don't require a password to join.
    /// </summary>
    /// <param name="forceSlowQuery">Forces to query up to 100 lobbies with 2 seperate api calls, since they are limited to 50 max on each call.</param>
    public async Task<IReadOnlyList<TtsSteamLobbyData>> RequestMatchMakingLobbiesAsync(bool forceSlowQuery = false)
    {
        if (QueryTime < DateTime.Now.AddSeconds(-15) && !forceSlowQuery)
            return LobbyData;

        var steamLst = new List<Lobby>();
        //The steam api only returns 50 
        if (_skippedServers || forceSlowQuery)
        {
            _logger.LogInformation("Running Steam API calls slowly.");
            //Steam API calls with an extra filter, to half the amount of servers queried at once.
            //TableTopSimulator is searching every single 
            steamLst.AddRange(await SteamMatchmaking.LobbyList
                .WithKeyValue("passworded", "False")
                .WithHigher("lobbypage", 29)
                .FilterDistanceWorldwide()
                .RequestAsync());
            //Waiting 10 seconds here is not necessary since we are running a steam-client and not a steam server which is rate limited.
            await Task.Delay(10000);
            steamLst.AddRange(await SteamMatchmaking.LobbyList
                .WithKeyValue("passworded", "False")
                .WithLower("lobbypage", 30)
                .FilterDistanceWorldwide()
                .RequestAsync());
        }
        else
            steamLst.AddRange(await SteamMatchmaking.LobbyList
                .WithKeyValue("passworded", "False")
                .FilterDistanceWorldwide()
                .RequestAsync());

        _skippedServers = steamLst.Count > 45;

        var lst = new List<TtsSteamLobbyData>();
        foreach (var steamLobby in steamLst)
        {
            lst.Add((TtsSteamLobbyData)steamLobby);
        }

        LobbyData = lst;
        return lst;
    }

    public void Dispose()
    {
        SteamClient.Shutdown();
    }
}