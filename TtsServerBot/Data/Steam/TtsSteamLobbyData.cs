using Steamworks;
using Steamworks.Data;

namespace TtsServerBot.Data.Steam;

/// <summary>
/// Wrapper Data object around a Steam Matchmaking Lobby from TableTop Simulator.
/// </summary>
public record TtsSteamLobbyData
{
    private const string TableTopHostName = "hostname";
    private const string TableTopGameName = "gamename";
    private const string TableTopMaxPlayers = "maxPlayers";
    private const string TableTopCurrentPlayers = "currentPlayers";
    private const string TableTopOwnerId = "ownerid";

    public SteamId Id { get; init; }
    public string HostName { get; init; }
    public string GameName { get; set; }
    public string MaxPlayers { get; init; }
    public string CurrentPlayer { get; set; }
    public string OwnerId { get; init; }
    
    public TtsSteamLobbyData(SteamId id, string hostName, string gameName, string maxPlayers, string currentPlayer, string ownerId)
    {
        Id = id;
        HostName = hostName;
        GameName = gameName;
        MaxPlayers = maxPlayers;
        CurrentPlayer = currentPlayer;
        OwnerId = ownerId;
    }

    public static explicit operator TtsSteamLobbyData(Lobby lobby)
    {
        string hostName = string.Empty;
        string gameName = string.Empty;
        string maxPlayers = string.Empty;
        string currentPlayer = string.Empty;
        string ownerId = string.Empty;

        foreach (var pair in lobby.Data)
        {
            if(pair.Key == TableTopHostName)
                hostName = pair.Value;
            else if(pair.Key == TableTopGameName)
                gameName = pair.Value;
            else if (pair.Key == TableTopMaxPlayers)
                maxPlayers = pair.Value;
            else if (pair.Key == TableTopCurrentPlayers)
                currentPlayer = pair.Value;
            else if (pair.Key == TableTopOwnerId)
                ownerId = pair.Value;
        }
        
        return new TtsSteamLobbyData(lobby.Id, hostName, gameName, maxPlayers, currentPlayer, ownerId);
    }
}