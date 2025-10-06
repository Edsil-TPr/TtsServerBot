using Discord;
using Discord.WebSocket;
using SteamWatcher.Services;
using TtsDiscordCommands.Commands.Base;

namespace TtsDiscordCommands.Commands.SlashCommands;

public class QueryLobbiesCmd : BaseCommand<SlashCommandProperties, SocketSlashCommand>
{
    public const string CommandId = "query_tts_lobbies";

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
            .WithDescription("Query currently open Tabletop Simulator Matchmaking Lobbies");

        return builder.Build();
    }

    public override async Task RunCommand(SocketSlashCommand commandArguments)
    {
        // await commandArguments.RespondAsync("Test");
        //
        await commandArguments.DeferAsync(true);
        // await commandArguments.RespondAsync("Loading lobbies...");
        var lobbies = await _steamService.RequestMatchMakingLobbiesAsync();
        var writer = new StringWriter();

        writer.WriteLine($"Currently {lobbies.Count} open Lobbies are:");
        // writer.WriteLine("```");
        foreach (var lobby in lobbies)
        {
            writer.WriteLine(GetMax(lobby.HostName, 22) + "-|-" + GetMax(lobby.GameName, 22));
        }

        string GetMax(string input, int max)
        {
            if(string.IsNullOrEmpty(input))
                return input;
            
            if(input.Length < max)
                return input;
            
            return input.Substring(0, max);
        }
        
        // writer.WriteLine("```");
        var text = GetMax(writer.ToString(), 1950);
        // await commandArguments.DeleteOriginalResponseAsync();
        // _client.GetGuild((ulong)commandArguments.GuildId).GetChannel()

        await commandArguments.FollowupAsync(text);
        // await commandArguments.RespondAsync(text);
        // await commandArguments.ModifyOriginalResponseAsync(t => t.Content = text);
        // await commandArguments.FollowupAsync(text, ephemeral: true);

        // await commandArguments.DeleteOriginalResponseAsync();
        //
        // await commandArguments.Channel.SendMessageAsync(text);
        // var channel = _client.GetGuild((ulong)commandArguments.GuildId).GetChannel(commandArguments.InteractionChannel.Id);
        // channel.
        // _client.GetChannel((ulong)commandArguments.ChannelId).

        // await commandArguments.ModifyOriginalResponseAsync(properties => properties.Content = writer.ToString());
    }
}