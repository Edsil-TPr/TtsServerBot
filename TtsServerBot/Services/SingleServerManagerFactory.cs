// using Microsoft.Extensions.DependencyInjection;
// using TtsWatcherDiscordBot.Database.DbModels;
// using TtsWatcherDiscordBot.Manager;
//
// namespace TtsWatcherDiscordBot.Services;
//
// public class SingleServerManagerFactory
// {
//     private readonly IServiceProvider _provider;
//     private List<SingleDiscordServerManager> _createdManagers = new();
//     
//     public SingleServerManagerFactory(IServiceProvider provider)
//     {
//         _provider = provider;
//     }
//
//     public SingleDiscordServerManager Create(DiscordServerModel serverToRepresent)
//     {
//         var server = _createdManagers.FirstOrDefault(x => x.DiscordServer.ServerId == serverToRepresent.ServerId);
//         if (server != null)
//             return server;
//             
//         using (var scope = _provider.CreateScope())
//         {
//             server = scope.ServiceProvider.GetService<SingleDiscordServerManager>();
//             server!.Initialize(serverToRepresent);
//             
//             return server;
//         }
//     }
// }