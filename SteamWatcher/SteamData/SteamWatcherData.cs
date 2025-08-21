namespace SteamWatcher.SteamData;

public class SteamWatcherData
{
    public delegate Task OnLobbyDataReceived(List<TtsSteamLobbyData> lobbyData);
    
    public readonly OnLobbyDataReceived _onLobbyDataReceived;

    public SteamWatcherData(OnLobbyDataReceived onLobbyDataReceived)
    {
        _onLobbyDataReceived = onLobbyDataReceived;
    }
}