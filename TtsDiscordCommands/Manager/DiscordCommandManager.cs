using Discord.Rest;
using Discord.WebSocket;

namespace TtsDiscordCommands.Manager;

public class DiscordCommandManager
{
    private readonly DiscordSocketClient _client;

    public DiscordCommandManager(DiscordSocketClient client)
    {
        _client = client;
        client.GuildAvailable += OnGuildAvailable;
    }

    private Task OnGuildAvailable(SocketGuild guild)
    {
        return Task.CompletedTask;
    }

}