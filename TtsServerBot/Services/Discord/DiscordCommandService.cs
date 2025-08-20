using Discord;
using Discord.WebSocket;

namespace TtsServerBot.Services.Discord;

public class DiscordCommandService
{
    private readonly DiscordSocketClient _client;

    public DiscordCommandService(DiscordSocketClient client)
    {
        _client = client;
    }
    
    public void StartAsync()
    { 
    }
}