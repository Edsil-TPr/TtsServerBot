using Discord.WebSocket;

namespace TtsWatcherDiscordBot.Manager.DiscordCommands;

public class GivePermissionDcmd : BaseTtsDcmd
{
    public override string CommandName { get; }
    
    public GivePermissionDcmd()
    {
        
    }
    
    protected override Task HandleCommandAsync(SocketSlashCommand cmd)
    {
        throw new NotImplementedException();
    }
}