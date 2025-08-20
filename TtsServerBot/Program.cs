using Discord.WebSocket;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TtsServerBot.Data;
using TtsServerBot.Services;
using TtsServerBot.Services.Discord;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TtsServerBot.Database;
using TtsServerBot.Manager;

namespace TtsServerBot
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var program = new Program();
            program.Initialize();
        }

        public void Initialize()
        {
            var collection = new ServiceCollection();
            RegisterServices(collection);
            var provider = collection.BuildServiceProvider();

            var discordManager = provider.GetService<DiscordManager>();
            
            var lobbyManager = provider.GetService<TtsServerManager>();
            // var app = config.Build();
            //
            // var discordApiKey = config["DiscordApiKey"];
        }

        private void RegisterServices(IServiceCollection coll)
        {
            coll.AddSingleton<DbService>();
            coll.AddSingleton<DiscordService>();
            coll.AddSingleton<SteamService>();
            coll.AddSingleton<SingleServerManagerFactory>();
            
            coll.AddSqlite<TtsDbContext>("Data Source=TtsServerBot.db");
            coll.AddEntityFrameworkSqlite();

            coll.AddSingleton<DiscordSocketClient>();
            
            coll.AddScoped<DiscordManager>();
            coll.AddScoped<TtsServerManager>();
            
            coll.AddScoped<SingleDiscordServerManager>();
            
            coll.AddLogging(config =>
            {
                config.AddConsole();
                config.SetMinimumLevel(LogLevel.Information);
            });
            
            var configuration = new ConfigurationBuilder()
                .AddUserSecrets<Program>()
                .Build();
            coll.Configure<ConfigSettings>(options =>
            {
                configuration.GetSection("GetSection").Bind(options);
            });
        }
    }
}