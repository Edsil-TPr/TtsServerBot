using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Steamworks;
using TtsServerBot.Data;
using TtsServerBot.Data.Steam;

namespace TtsServerBot.Services;

public class SteamService : IDisposable
{
    private readonly ILogger<SteamService> _logger;

    public SteamService(ILogger<SteamService> logger)
    {
        if(SteamClient.IsValid)
            throw new Exception("Steam service is already running.");
        
        _logger = logger;
    }

    internal void Initialize()
    {
        SteamClient.Init(286160);
        _logger.LogInformation("Steam service initialized.");
    }

    public async Task<List<TtsSteamLobbyData>> RequestMatchMakingLobbies()
    {
        var steamInfo = await SteamMatchmaking.LobbyList
            .WithKeyValue("passworded", "False")
            .FilterDistanceWorldwide()
            .RequestAsync();

        _logger.LogDebug($"Found {steamInfo.Length} public lobbies.");
        
        var lst = new List<TtsSteamLobbyData>();
        foreach (var steamLobby in steamInfo)
        {
            lst.Add((TtsSteamLobbyData)steamLobby);
        }

        return lst;
    }
    
    public void Dispose()
    {
        SteamClient.Shutdown();
    }
}