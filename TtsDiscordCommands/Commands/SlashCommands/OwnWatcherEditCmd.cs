using Discord;
using Discord.WebSocket;
using TtsDatabase.Services;
using TtsDiscordCommands.Commands.Base;

namespace TtsDiscordCommands.Commands.SlashCommands;

/// <summary>
/// Command to edits a discord users own filter.
/// </summary>
public class OwnWatcherEditCmd : BaseSlashCommand
{
    public const string CommandId = "self_watcher_edit";

    public const string CreateWatcher = "create_watcher";
    public const string EditWatcher = "edit_watcher";
    public const string DeleteWatcher = "delete_watcher";

    public const string GameName = "game_name";
    public const string HosterSteamId = "steam_id_host";
    public const string ChannelToInteractWith = "channel_interaction_target";
    public const string ChannelMessage = "channel_message";
    public const string UpdatePlayerCount = "update_player_count";

    private readonly DbService _dbService;

    public OwnWatcherEditCmd(DbService dbService) : base(CommandId)
    {
        _dbService = dbService;
    }

    public override SlashCommandProperties GetCommand()
    {
        var builder = new SlashCommandBuilder()
            .WithName(CommandId)
            .WithDescription("Edit your own watcher filter")
            .AddOption(new SlashCommandOptionBuilder()
                .WithName(CreateWatcher)
                .WithDescription(
                    "Create a new watcher looking for a TTS server with this games name")
                .WithType(ApplicationCommandOptionType.String)
                .AddOption(new SlashCommandOptionBuilder()
                    .WithName(ChannelToInteractWith)
                    .WithDescription("The discord text channel that the interactions should appear in")
                    .WithRequired(true)
                    .WithType(ApplicationCommandOptionType.Channel)
                    .AddOption(new SlashCommandOptionBuilder()
                        .WithName(ChannelMessage)
                        .WithDescription("The message that should appear when the watcher finds your lobby.")
                        .WithRequired(true)
                        .WithType(ApplicationCommandOptionType.String)
                        .AddOption(new SlashCommandOptionBuilder()
                            .WithName(HosterSteamId)
                            .WithDescription(
                                "The steam id hosting that TTS game, default takes your discord accounts steam account reference.")
                            .WithRequired(false)
                            .WithType(ApplicationCommandOptionType.String)
                        )
                        .AddOption(new SlashCommandOptionBuilder()
                            .WithName(UpdatePlayerCount)
                            .WithDescription(
                                "Keeps a message updated, with the current player count of the found server")
                            .WithRequired(false)
                            .WithType(ApplicationCommandOptionType.Boolean)))))
            .AddOption(new SlashCommandOptionBuilder()
                .WithName(DeleteWatcher));
        // .AddOption(new SlashCommandOptionBuilder()
        // .WithName(HosterSteamId)
        // .WithDescription("How exactly the TTS game name is.")
        // .WithRequired(true)
        // .WithType(ApplicationCommandOptionType.String)


        return builder.Build();
    }

    public override Task RunCommand(SocketSlashCommand commandArguments)
    {
        throw new NotImplementedException();
    }
}