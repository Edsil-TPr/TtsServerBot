using Discord;
using Discord.WebSocket;

namespace TtsDiscordCommands.Commands.SlashCommands.Admin;

//SubCommand of the "admin watcher command" to create a new watcher with an unique id. 
public partial class AdminWatcherCmd
{
    public const string AdminWatcherCreateId = "create";

    public const string AdminWatcherUniqueName = "unique_name";
    public const string GameName = "game_name";
    public const string HosterSteamId = "steam_id_host";
    public const string ChannelToInteractWith = "channel_interaction_target";
    public const string ChannelMessage = "channel_message";
    public const string UpdatePlayerCount = "update_player_count";

    private SlashCommandOptionBuilder CreateOption => new SlashCommandOptionBuilder()
        .WithName(AdminWatcherCreateId)
        .WithDescription("create a new watcher.")
        .WithType(ApplicationCommandOptionType.SubCommand)
        .AddOption(new SlashCommandOptionBuilder()
            .WithName(AdminWatcherUniqueName)
            .WithDescription("An unique id not used on this server.")
            .WithRequired(false))
        .AddOption(new SlashCommandOptionBuilder()
            .WithName(GameName)
            .WithDescription("The exact name of the game searched.")
            .WithRequired(true)
            .WithType(ApplicationCommandOptionType.String))
        .AddOption(new SlashCommandOptionBuilder()
            .WithName(HosterSteamId)
            .WithDescription(
                "The steam id hosting")
            .WithMinLength(17)
            .WithMaxLength(17)
            .WithRequired(false)
            .WithType(ApplicationCommandOptionType.String))
        .AddOption(new SlashCommandOptionBuilder()
            .WithName(ChannelToInteractWith)
            .WithDescription("The discord text channel that the interactions should appear in")
            .WithRequired(true)
            .WithType(ApplicationCommandOptionType.Channel))
        .AddOption(new SlashCommandOptionBuilder()
            .WithName(ChannelMessage)
            .WithDescription("The message that should appear when the watcher finds your lobby.")
            .WithRequired(true)
            .WithType(ApplicationCommandOptionType.String))
        .AddOption(new SlashCommandOptionBuilder()
            .WithName(UpdatePlayerCount)
            .WithDescription(
                "Keeps a message updated, with the current player count of the found server")
            .WithRequired(false)
            .WithType(ApplicationCommandOptionType.Boolean));

    public Task CreateWatcher(SocketSlashCommand commandArguments, SocketSlashCommandDataOption optionData)
    {
        return Task.CompletedTask;
    }

    private void ReadCreateOptions(SocketSlashCommandDataOption optionData,
        out string adminName, out string gameName, out ulong channelTarget,
        out string message, out string steamId, out bool updatePlayerCount)
    {
        adminName = null;
        gameName = null;
        channelTarget = 0;
        message = null;
        steamId = null;
        updatePlayerCount = false;
    }
}