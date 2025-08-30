// using TtsWatcherDiscordBot.Data.Steam;
// using TtsWatcherDiscordBot.Database.DbModels;
//
// namespace TtsWatcherDiscordBot.Manager;
//
// public class SingleDiscordServerManager
// {
//     public List<TtsSteamLobbyData> ManagedServers { get; set; } = new();
//     public DiscordServerModel DiscordServer { get; private set; }
//     
//     public void Initialize(DiscordServerModel discordServer)
//     {
//         if (DiscordServer != null)
//             throw new InvalidOperationException("Already initialized");
//         
//         DiscordServer = discordServer;
//     }
//
//     public Task<bool> SearchAsync(List<TtsSteamLobbyData> updatedLobbies)
//     {
//         var lst = new List<TtsSteamLobbyData>();
//         foreach (var updatedLobbyData in updatedLobbies)
//         {
//             var managed = ManagedServers.FirstOrDefault(x => x.Id == updatedLobbyData.Id);
//             
//         }
//
//         return Task.FromResult(false);
//     }
//
//     public void UpdateEntry()
//     {
//         
//     }
//
//     private bool lobbyFilter(TtsSteamLobbyData lobbyData)
//     {
//         return false;
//     }
// }