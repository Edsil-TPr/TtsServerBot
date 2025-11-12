using BotCommands;
using BotCommands.Commands;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NetCord.Hosting.Gateway;
using NetCord.Hosting.Services.ApplicationCommands;
using SteamWatcher;
using TtsDatabase;
using TtsWatcherDiscordBot.Data;

namespace TtsBot;

class Program
{
    public static Task Main(string[] args)
    {
        var program = new Program();
        return program.InitializeAsync();
    }

    public Task InitializeAsync()
    {
        var host = Host.CreateDefaultBuilder();
        var test = host.Build();

        //test.AddSlashCommand < QueryWatcherCmd>();

        var collection = new ServiceCollection();
        RegisterServices(collection);

        var provider = collection.BuildServiceProvider();

        return null;
    }

    private void RegisterServices(ServiceCollection coll)
    {
        SteamWatcherRegistry.Register(coll);
        DataBaseRegistry.Register(coll);

        coll.AddSingleton<CancellationTokenSource>();

        coll.AddLogging(config =>
        {
            config.AddConsole();
            config.SetMinimumLevel(LogLevel.Information);
        });

        var configuration = new ConfigurationBuilder()
            .AddUserSecrets<Program>()
            .Build();
        coll.Configure<ConfigSettings>(options => { configuration.GetSection("Tokens").Bind(options); });

        //Discord section
        coll.RegisterTtsCommands();

        coll.AddDiscordGateway();
        coll.ConfigureDiscordGateway((discordOptions, provider) =>
        {
            var setting = provider.GetRequiredService<IOptions<ConfigSettings>>();

            discordOptions.Token = setting.Value.DiscordToken;
        });

        coll.AddApplicationCommands<QueryWatcherCmd>();
        coll.AddApplicationCommands();
    }
}