using Discord.WebSocket;
using Microsoft.Extensions.DependencyInjection;
using TtsDiscordCommands.Commands.Base;
using TtsDiscordCommands.Commands.SlashCommands;
using TtsDiscordCommands.Commands.SlashCommands.OwnWatcherCommands;
using TtsDiscordCommands.Manager;

namespace TtsDiscordCommands
{
    public static class DiscordCommandRegistry
    {
        public static void RegisterCommands(ServiceCollection serviceCollection)
        {
            serviceCollection.AddSingleton<DiscordCommandManager>();
            serviceCollection.AddSingleton<GuildManager>();

            serviceCollection.RegisterDiscordCommand<SetUserPermissionCmd>();
            serviceCollection.RegisterDiscordCommand<QueryLobbiesCmd>();
            
            serviceCollection.RegisterDiscordCommand<CreateOwnWatcherCmd>();
            serviceCollection.RegisterDiscordCommand<DeleteOwnWatcherCmd>();
            serviceCollection.RegisterDiscordCommand<EditOwnWatcherCmd>();
        }

        private static void RegisterDiscordCommand<TCommand>(this ServiceCollection serviceCollection) 
            where TCommand : class, IBaseCommand
        {
            serviceCollection.AddTransient<IBaseCommand, TCommand>();
        }
    }
}
