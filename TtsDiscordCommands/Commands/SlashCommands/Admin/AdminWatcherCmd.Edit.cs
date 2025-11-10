using Discord;
using Discord.WebSocket;

namespace TtsDiscordCommands.Commands.SlashCommands.Admin;

//SubCommand of the "admin watcher command" to edit a watcher active on this discord server.
public partial class AdminWatcherCmd
{
    public const string AdminWatcherEditId = "edit";

    public const string EditByDiscordUser = "from_user";
    public const string EditById = "from_unique_name";

    public const string EditGameName = "edit_game_name";
    public const string EditHosterSteamId = "edit_hoster_steam_id";
    public const string EditChannelToInteractWith = "edit_channel_to_interact_with";
    public const string EditChannelMessage = "edit_channel_message";
    public const string EditUpdatePlayerCount = "edit_update_player_count";

    public SlashCommandOptionBuilder EditOption => new SlashCommandOptionBuilder()
        .WithName(AdminWatcherEditId)
        .WithDescription("Edit a command from this server.")
        .WithType(ApplicationCommandOptionType.SubCommand);

    public Task EditWatcher(SocketSlashCommand commandArguments, SocketSlashCommandDataOption optionData)
    {
        return Task.CompletedTask;
    }
    
    private void ReadEditOptions(SocketSlashCommandDataOption optionData,
        out string? adminId, out string? user,
        out string? gameName, out ulong? channelTarget, out string? message, out string? steamId,
        out bool? updatePlayerCount)
    {
        adminId = null;
        user = null;
        
        gameName = null;
        channelTarget = null;
        message = null;
        steamId = null;
        updatePlayerCount = null;
    }
}