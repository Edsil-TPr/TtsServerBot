using Microsoft.Extensions.DependencyInjection;
using SteamWatcher.Services;
using SteamWatcher.SteamData;

namespace SteamWatcher
{
    public static class SteamWatcherRegistry
    {
        public static void Register(ServiceCollection collection)
        {
            collection.AddSingleton<SteamService>();
            collection.AddSingleton<SteamLobbyTimerService>();
        }

        /// <summary>
        /// Initializes the local Steam client and runs the infinite loop to read the TTS Matchmaking Data.
        /// </summary>
        public static Task StartSteamWatcherAsync(ServiceProvider provider, SteamWatcherData data)
        {
            var timer = provider.GetRequiredService<SteamLobbyTimerService>();
            timer.Init(data);

            return timer.StartAsync();
        }
    }
}
