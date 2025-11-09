using Discord;
using Discord.WebSocket;

namespace TtsDiscordCommands.Commands.SlashCommands.QueryCommands;

//Subcommand to query multiple of the server watchers with some filter options.
public partial class QueryWatcherCmd
{
    public const string GetListId = "get_multiple";

    public const string ListType = "list_filter";
    
    public const string OnlyAdminOwned = "Only admin watchers";
    public const string OnlyUserOwned = "Only user watchers";
    public const string GetAll = "All";
    
    private SlashCommandOptionBuilder GetListOption => new SlashCommandOptionBuilder()
        .WithName(GetListId)
        .WithDescription("Query the server watchers.")
        .WithType(ApplicationCommandOptionType.SubCommand)
        .WithRequired(false)
        .AddOption(new SlashCommandOptionBuilder()
            .WithName(ListType)
            .WithDescription("List filters.")
            .AddChoice(OnlyAdminOwned, OnlyAdminOwned)
            .AddChoice(OnlyUserOwned, OnlyUserOwned)
            .AddChoice(GetAll, GetAll)
            .WithRequired(true));

    public async Task QueryList(SocketSlashCommand commandArguments, SocketSlashCommandDataOption optionData)
    {
        var guildId = commandArguments.GuildId ?? throw new NullReferenceException("GuildId is null");

        // var list = await _dbService.GetWatchFilters(guildId, null, null);

        //TODO Respond and visualize the queried WatchFilter model. 
    }
    
    private void ReadQueryListOptions(SocketSlashCommandDataOption optionData,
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