using Discord;
using Discord.WebSocket;
using SteamWatcher.Services;
using SteamWatcher.SteamData;
using TtsDiscordCommands.Commands.Base;

namespace TtsDiscordCommands.Commands.SlashCommands.QueryCommands;

public class QueryLobbiesCmd : BaseCommand<SlashCommandProperties, SocketSlashCommand>
{
    public const string CommandId = "query_tts_lobbies";
    //public const string ForceDataUpdate = "force_update";

    private readonly SteamService _steamService;
    private readonly DiscordSocketClient _client;

    public QueryLobbiesCmd(SteamService steamService, DiscordSocketClient client) : base(CommandId)
    {
        _steamService = steamService;
        _client = client;
    }

    public override SlashCommandProperties GetCommand()
    {
        var builder = new SlashCommandBuilder()
                .WithName(CommandId)
                .WithDescription("Query currently open Tabletop Simulator Matchmaking Lobbies")
            // .AddOption(new SlashCommandOptionBuilder()
            //     .WithName(ForceDataUpdate)
            //     .WithDescription("Make a new Steam Matchmaking API request, to get the current Data.")
            //     .WithType(ApplicationCommandOptionType.Boolean)
            //     .WithDefault(false)
            //     .WithRequired(false))
            ;

        return builder.Build();
    }

    public override Task RunCommand(SocketSlashCommand commandArguments)
    {
        var data = commandArguments.Data.Options.FirstOrDefault();
        var forceLiveData = (bool)(data?.Value ?? false);

        //TODO Somehow get live data working even though the 3 second discord slash command response limit.         
        if (forceLiveData)
        {
            return LiveDataReaction(commandArguments);
        }

        return CachedDataReaction(commandArguments);
    }

    private async Task LiveDataReaction(SocketSlashCommand commandArguments)
    {
        // await commandArguments.RespondAsync("Test");

        //Telling the user that the command is aknowledged and worked on.
        await commandArguments.DeferAsync(true, new RequestOptions() { Timeout = 40000 });
        // await commandArguments.RespondAsync("Loading lobbies...");
        var lobbies = await _steamService.RequestMatchMakingLobbiesAsync(true);

        await commandArguments.DeleteOriginalResponseAsync();

        await commandArguments.RespondWithFileAsync(BuildLobbyFile(lobbies), "lobby_data.txt",
            $"Found {lobbies.Count} currently open lobbies:");
    }

    private Task CachedDataReaction(SocketSlashCommand commandArguments)
    {
        var channel = _client.GetChannel((ulong)commandArguments.ChannelId) as ISocketMessageChannel;
        var timeDiff = DateTime.Now - _steamService.QueryTime;
        var cachecLobbies = _steamService.LobbyData;
        return commandArguments.RespondWithFileAsync(BuildLobbyFile(cachecLobbies), "lobby_data.txt",
            $"Found {cachecLobbies.Count} lobbies, last update was {timeDiff.Seconds} seconds ago:");
    }

    private Stream BuildLobbyFile(IReadOnlyList<TtsSteamLobbyData> lobbies)
    {
        var memoryStream = new MemoryStream();
        var stream = new StreamWriter(memoryStream);
        foreach (var lobby in lobbies)
        {
            stream.WriteLine(lobby.ToString());
        }

        return memoryStream;
    }
}