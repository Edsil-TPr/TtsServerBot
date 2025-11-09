using System.Text.Json;
using System.Text.Json.Serialization;
using Discord.WebSocket;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TtsWatcherDiscordBot.Data;
using TtsWatcherDiscordBot.Services.Discord;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SteamWatcher;
using SteamWatcher.Services;
using SteamWatcher.SteamData;
using TtsDatabase;
using TtsDatabase.Database;
using TtsDiscordCommands;
using TtsWatcherDiscordBot.Manager;
using JsonConverter = Newtonsoft.Json.JsonConverter;

namespace TtsWatcherDiscordBot
{
    public class Program
    {
        public static Task Main(string[] args)
        {
            var program = new Program();
            return program.InitializeAsync();
        }

        public async Task InitializeAsync()
        {
            var collection = new ServiceCollection();
            RegisterServices(collection);
            var provider = collection.BuildServiceProvider();

            //var context = provider.GetService<TtsDbContext>();
            //context.Database.EnsureDeleted();
            //context.Database.EnsureCreated();

            var setting = provider.GetRequiredService<IOptions<ConfigSettings>>();

            var discordManager = provider.GetRequiredService<DiscordManager>();
            await discordManager.StartAsync(setting.Value.DiscordToken);

            var timer = provider.GetRequiredService<SteamLobbyTimerService>();
            var steamService = provider.GetRequiredService<SteamService>();
            steamService.LobbyData = SteamTestData.GetTestData();
             //timer.Init(new SteamWatcherData(_ => { return Task.CompletedTask; }));
            // Creating default data.
             //var lobbies = await steamService.RequestMatchMakingLobbiesAsync(true);
             //var data = JsonSerializer.Serialize(lobbies, new JsonSerializerOptions() { PropertyNameCaseInsensitive = true });

            await Task.Delay(-1);

            //StartSteamWatcherAsync is an infinite looping Task.
            await SteamWatcherRegistry.StartSteamWatcherAsync(provider, new SteamWatcherData(_ => { return Task.CompletedTask; }));
        }

        private void RegisterServices(ServiceCollection coll)
        {
            SteamWatcherRegistry.Register(coll);
            DiscordCommandRegistry.RegisterCommands(coll);
            DataBaseRegistry.Register(coll);

            coll.AddSingleton<CancellationTokenSource>();

            coll.AddSingleton<DiscordService>();
            coll.AddSingleton<DiscordSocketClient>();

            coll.AddScoped<DiscordManager>();
            coll.AddScoped<MainManager>();

            coll.AddLogging(config =>
            {
                config.AddConsole();
                config.SetMinimumLevel(LogLevel.Information);
            });

            var configuration = new ConfigurationBuilder()
                .AddUserSecrets<Program>()
                .Build();
            coll.Configure<ConfigSettings>(options => { configuration.GetSection("Tokens").Bind(options); });
        }
    }
}