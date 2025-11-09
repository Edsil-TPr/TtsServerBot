using Microsoft.Extensions.DependencyInjection;
using TtsDiscordCommands.Commands.Base;
using TtsDiscordCommands.Commands.SlashCommands.Admin;
using TtsDiscordCommands.Commands.SlashCommands.OwnWatcherCommands;
using TtsDiscordCommands.Commands.SlashCommands.QueryCommands;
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
            serviceCollection.RegisterDiscordCommand<AdminWatcherCmd>();
            
            serviceCollection.RegisterDiscordCommand<OwnWatcherCmd>();

            serviceCollection.RegisterDiscordCommand<QueryWatcherCmd>();
            serviceCollection.RegisterDiscordCommand<QueryLobbiesCmd>();
        }

        private static void RegisterDiscordCommand<TCommand>(this ServiceCollection serviceCollection)
            where TCommand : class, IBaseCommand
        {
            serviceCollection.AddTransient<IBaseCommand, TCommand>();
        }
    }
}