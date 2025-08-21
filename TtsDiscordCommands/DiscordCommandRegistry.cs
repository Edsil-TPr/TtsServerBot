using Discord.WebSocket;
using Microsoft.Extensions.DependencyInjection;
using TtsDiscordCommands.Commands.Base;

namespace TtsDiscordCommands
{
    public class DiscordCommandRegistry
    {
        private readonly DiscordSocketClient _client;
        private readonly ServiceProvider _provider;

        public DiscordCommandRegistry(DiscordSocketClient client, ServiceProvider provider)
        {
            _client = client;
            _provider = provider;
            _client.Ready += ClientOnReady;
        }

        private async Task ClientOnReady()
        {
            foreach (var command in _provider.GetServices<IBaseCommand>())
            {
                await command.Register(_client);
            }
            
        }

       
    }
}
