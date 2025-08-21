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

        public static Task StartSteamWatcherAsync(ServiceProvider provider, SteamWatcherData data)
        {
            var timer = provider.GetService<SteamLobbyTimerService>();
            timer.Init(data);
            return Task.Run(timer.StartAsync);
        }
    }
}
