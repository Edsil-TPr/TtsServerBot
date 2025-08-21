using Discord.WebSocket;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TtsWatcherDiscordBot.Data;
using TtsWatcherDiscordBot.Services;
using TtsWatcherDiscordBot.Services.Discord;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SteamWatcher;
using SteamWatcher.SteamData;
using TtsWatcherDiscordBot.Database;
using TtsWatcherDiscordBot.Manager;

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
            var setting = provider.GetService<IOptions<ConfigSettings>>();

            var discordManager = provider.GetService<DiscordManager>();
            await discordManager.StartAsync(setting.Value.DiscordToken);

            await Task.Delay(-1);

            SteamWatcherRegistry.StartSteamWatcherAsync(provider,
                new SteamWatcherData(_ => { return Task.CompletedTask; }));

            // var mainManager = provider.GetService<MainManager>();
            // await mainManager.InitializeAsync();
            // var app = config.Build();
            //
            // var discordApiKey = config["DiscordApiKey"];
        }

        private void RegisterServices(ServiceCollection coll)
        {
            SteamWatcherRegistry.Register(coll);

            coll.AddSingleton<DbService>();
            coll.AddSingleton<DiscordService>();
            coll.AddSingleton<DiscordCommandService>();
            coll.AddSingleton<SingleServerManagerFactory>();

            coll.AddDbContext<TtsDbContext>();
            coll.AddEntityFrameworkSqlite();

            coll.AddSingleton<DiscordSocketClient>();

            coll.AddScoped<DiscordManager>();
            coll.AddScoped<MainManager>();

            coll.AddScoped<SingleDiscordServerManager>();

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