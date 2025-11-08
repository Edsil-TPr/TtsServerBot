using Steamworks;
using Steamworks.Data;

namespace SteamWatcher.SteamData;

/// <summary>
/// Wrapper Data object around a Steam Matchmaking Lobby from TableTop Simulator.
/// </summary>
public record TtsSteamLobbyData
{
    private const string TableTopHostName = "hostname";
    private const string TableTopGameName = "gamename";
    private const string TableTopMaxPlayers = "maxplayers";
    private const string TableTopCurrentPlayers = "currentplayers";
    private const string TableTopOwnerId = "ownerid";

    public SteamId Id { get; init; }
    public string HostName { get; init; }
    public string GameName { get; set; }
    public string MaxPlayers { get; init; }
    public string CurrentPlayer { get; set; }
    public string OwnerId { get; init; }

    public TtsSteamLobbyData(SteamId id, string hostName, string gameName, string maxPlayers, string currentPlayer,
        string ownerId)
    {
        Id = id;
        HostName = hostName;
        GameName = gameName;
        MaxPlayers = maxPlayers;
        CurrentPlayer = currentPlayer;
        OwnerId = ownerId;
    }

    public override string ToString()
    {
        var t = "";
        t = CurrentPlayer + "/" + MaxPlayers + "\t";
        if (HostName.Length > 25)
            t += HostName[..24] + " ";
        else
            t += HostName + "                         "[..(25 - HostName.Length)];

        t += GameName.Replace("\r", "").Replace("\n", "");
        return t;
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
            //somehow the key name of the lobby data is not consistently written as "gamename" or "gameName", so we lowercase it here.
            switch (pair.Key.ToLower())
            {
                case TableTopHostName:
                    hostName = pair.Value;
                    break;
                case TableTopGameName:
                    gameName = pair.Value;
                    break;
                case TableTopMaxPlayers:
                    maxPlayers = pair.Value;
                    break;
                case TableTopCurrentPlayers:
                    currentPlayer = pair.Value;
                    break;
                case TableTopOwnerId:
                    ownerId = pair.Value;
                    break;
            }
            
        }

        if (hostName.Contains("Rage"))
        {
            try
            {
                
            }
            catch (Exception)
            {
                
            }
        }

        return new TtsSteamLobbyData(lobby.Id, hostName, gameName, maxPlayers, currentPlayer, ownerId);
    }
}