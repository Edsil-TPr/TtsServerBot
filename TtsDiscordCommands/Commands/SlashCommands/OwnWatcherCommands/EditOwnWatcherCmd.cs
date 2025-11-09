using Discord;
using Discord.WebSocket;
using TtsDatabase.Services;
using TtsDiscordCommands.Commands.Base;

namespace TtsDiscordCommands.Commands.SlashCommands.OwnWatcherCommands;

public class EditOwnWatcherCmd : BaseSlashCommand
{
    public const string CommandId = "edit_own_watcher";

    public const string EditGameName = "edit_game_name";
    public const string EditHosterSteamId = "edit_hoster_steam_id";
    public const string EditChannelToInteractWith = "edit_channel_to_interact_with";
    public const string EditChannelMessage = "edit_channel_message";
    public const string EditUpdatePlayerCount = "edit_update_player_count";

    private readonly DbService _dbService;

    public EditOwnWatcherCmd(DbService dbService) : base(CommandId)
    {
        _dbService = dbService;
    }

    public override SlashCommandProperties GetCommand()
    {
        var builder = new SlashCommandBuilder()
            .WithName(CommandId)
            .WithDescription("Edit your own watcher")
            .AddOption(new SlashCommandOptionBuilder()
                .WithName(EditGameName)
                .WithDescription("Edit the game name for your watcher")
                .WithRequired(false)
                .WithType(ApplicationCommandOptionType.String))
            .AddOption(new SlashCommandOptionBuilder()
                .WithName(EditHosterSteamId)
                .WithDescription("Edit the steam id that must host your watcher")
                .WithMinLength(17)
                .WithMaxLength(17)
                .WithRequired(false)
                .WithType(ApplicationCommandOptionType.String))
            .AddOption(new SlashCommandOptionBuilder()
                .WithName(EditChannelToInteractWith)
                .WithDescription("Edits the channel, that gets interacted with.")
                .WithRequired(false)
                .WithType(ApplicationCommandOptionType.Channel))
            .AddOption(new SlashCommandOptionBuilder()
                .WithName(EditChannelMessage)
                .WithDescription("Edits the message, that appears when the watcher finds a fit.")
                .WithRequired(false)
                .WithType(ApplicationCommandOptionType.String))
            .AddOption(new SlashCommandOptionBuilder()
                .WithName(EditUpdatePlayerCount)
                .WithDescription("Edit if a current player count message should be handled.")
                .WithRequired(false)
                .WithType(ApplicationCommandOptionType.Boolean));

        return builder.Build();
    }

    public override async Task RunCommand(SocketSlashCommand commandArguments)
    {
        var guildId = commandArguments.GuildId ?? throw new NullReferenceException("GuildId is null");
        var userId = commandArguments.User?.Id ?? throw new NullReferenceException("User is null");

        ReadOptions(commandArguments,
            out string? gameName,
            out ulong? channelTarget,
            out string? message,
            out string? steamId,
            out bool? updatePlayerCount);

        if (string.IsNullOrEmpty(gameName)
            && channelTarget is null && string.IsNullOrEmpty(message)
            && string.IsNullOrEmpty(steamId) && updatePlayerCount is null)
        {
            await commandArguments.RespondAsync($"Atleast one parameter must be set.", ephemeral: true);
            return;
        }

        if (!await _dbService.TryEditWatchFilterModel(guildId, userId, gameName, channelTarget, message, steamId,
                updatePlayerCount))
        {
            await commandArguments.RespondAsync($"No watcher found to edit.", ephemeral: true);
            return;
        }
        
        //TODO Add a button to trigger an ephermal test action, so the user can try the watcher out. 
        await commandArguments.RespondAsync("Updated watcher", ephemeral: true);
    }

    private void ReadOptions(SocketSlashCommand cmdArgument,
        out string? gameName, out ulong? channelTarget, out string? message, out string? steamId,
        out bool? updatePlayerCount)
    {
        gameName = null;
        channelTarget = null;
        message = null;
        steamId = null;
        updatePlayerCount = null;

        foreach (var optionData in cmdArgument.Data.Options)
        {
            switch (optionData.Name)
            {
                case EditGameName:
                    gameName = (string)optionData.Value;
                    break;
                case EditChannelToInteractWith:
                    channelTarget = (ulong)optionData.Value;
                    break;
                case EditChannelMessage:
                    message = (string)optionData.Value;
                    break;
                case EditHosterSteamId:
                    steamId = (string)optionData.Value;
                    break;
                case EditUpdatePlayerCount:
                    updatePlayerCount = (bool)optionData.Value;
                    break;
            }
        }
    }
}