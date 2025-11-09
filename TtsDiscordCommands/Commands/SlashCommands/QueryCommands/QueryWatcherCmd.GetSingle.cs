using Discord;
using Discord.WebSocket;

namespace TtsDiscordCommands.Commands.SlashCommands.QueryCommands;

//Subcommand to query a single server watcher with some filter options.
public partial class QueryWatcherCmd
{
    public const string GetOneId = "get_one";
    
    public const string FromUser = "from_user";
    public const string FromAdminId = "from_admin_id";

    private SlashCommandOptionBuilder GetOneOption => new SlashCommandOptionBuilder()
        .WithName(GetOneId)
        .WithDescription("Query a single watcher.")
        .WithType(ApplicationCommandOptionType.SubCommand)
        .AddOption(new SlashCommandOptionBuilder()
            .WithName(FromUser)
            .WithDescription("The user linked to the watcher.")
            .WithRequired(false)
            .WithType(ApplicationCommandOptionType.User))
        .AddOption(new SlashCommandOptionBuilder()
            .WithName(FromAdminId)
            .WithDescription("The admin id from the watcher.")
            .WithRequired(false)
            .WithType(ApplicationCommandOptionType.String));

    public async Task QueryOne(SocketSlashCommand commandArguments, SocketSlashCommandDataOption optionData)
    {
        ReadQueryOneOptions(optionData, 
            out ulong? userId,
            out string? adminId);
        
        var guildId = commandArguments.GuildId ?? throw new NullReferenceException("GuildId is null");
        var ownUserId = commandArguments.User?.Id ?? throw new NullReferenceException("User is null");

        if(userId is null && adminId is null)
            userId = ownUserId;
        
        var watcher = await _dbService.GetSingleWatchFilter(guildId, userId, adminId);

        if (watcher is null)
        {
            if (userId == ownUserId)
            {
                await commandArguments.RespondAsync($"No watcher found linked to your account.", ephemeral: true);
                return;
            }
            else if (!string.IsNullOrEmpty(adminId))
            {
                await commandArguments.RespondAsync($"No admin watcher found with the id {adminId}");
                return;
            }
            
            await commandArguments.RespondAsync($"No watcher found for @{userId.ToString() ?? adminId}.", ephemeral: true);
            return;
        }
        
        //TODO Respond and visualize the queried WatchFilter model. 
    }

    private void ReadQueryOneOptions(SocketSlashCommandDataOption optionData,
        out ulong? userId, out string? adminId)
    {
        userId = null;
        adminId = null;

        foreach (var option in optionData.Options)
        {
            switch (option.Name)
            {
                case FromUser:
                    userId = (ulong)option.Value;
                    break;
                case FromAdminId:
                    adminId = (string)option.Value;
                    break;
            }
        }
    }
}