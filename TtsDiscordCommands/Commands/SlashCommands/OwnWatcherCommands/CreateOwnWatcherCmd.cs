using Discord;
using Discord.WebSocket;
using TtsDatabase.Database.DatabaseModels;
using TtsDatabase.Services;
using TtsDiscordCommands.Commands.Base;

namespace TtsDiscordCommands.Commands.SlashCommands.OwnWatcherCommands;

public class CreateOwnWatcherCmd : BaseSlashCommand
{
    public const string CommandId = "create_own_watcher";

    public const string GameName = "game_name";
    public const string HosterSteamId = "steam_id_host";
    public const string ChannelToInteractWith = "channel_interaction_target";
    public const string ChannelMessage = "channel_message";
    public const string UpdatePlayerCount = "update_player_count";

    private readonly DbService _dbService;
    private readonly DiscordSocketClient _client;

    public CreateOwnWatcherCmd(DbService dbService, DiscordSocketClient client) : base(CommandId, PermissionLevel.EditOwn)
    {
        _dbService = dbService;
        _client = client;
    }

    public override SlashCommandProperties GetCommand()
    {
        var builder = new SlashCommandBuilder()
            .WithName(CommandId)
            .WithDescription("Create your own watcher linked to your discord account.")
            .AddOption(new SlashCommandOptionBuilder()
                .WithName(GameName)
                .WithDescription("The exact name of the game you want to search for.")
                .WithMinLength(1)
                .WithRequired(true)
                .WithType(ApplicationCommandOptionType.String))
            .AddOption(new SlashCommandOptionBuilder()
                .WithName(HosterSteamId)
                .WithDescription(
                    "The steam id hosting, otherwise tries reading your discord -> steam account connection.")
                .WithMinLength(17)
                .WithMaxLength(17)
                .WithRequired(true)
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
                .WithType(ApplicationCommandOptionType.Boolean)
            );

        return builder.Build();
    }

    public override async Task RunCommand(SocketSlashCommand commandArguments)
    {
        await commandArguments.DeferAsync(true);

        ReadOptions(commandArguments,
            out string gameName,
            out ulong channelTarget,
            out string message,
            out string steamId,
            out bool updatePlayerCount);

        var guildId = commandArguments.GuildId ?? throw new NullReferenceException("GuildId is null");
        var userId = commandArguments.User?.Id ?? throw new NullReferenceException("User is null");

        if (string.IsNullOrEmpty(gameName.Trim()))
        {
            await commandArguments.RespondAsync("Game name can not be empty.", ephemeral: true);
            return;
        }

        if (string.IsNullOrEmpty(message.Trim()))
        {
            await commandArguments.RespondAsync("Message can not be empty.", ephemeral: true);
            return;
        }

        //Steam ids are always 17 numbers long.
        if (string.IsNullOrEmpty(steamId.Trim()) || steamId.Length != 17)
        {
            await commandArguments.RespondAsync("Invalid steam id.", ephemeral: true);
            return;
        }

        //Checking if the discord user already has their own watcher active, otherwise create it now.
        if (!await _dbService.TryCreateOwnWatcher(guildId, userId,
                gameName, channelTarget, message, steamId, updatePlayerCount))
        {
            await commandArguments.RespondAsync(
                $"Your user already has a watcher instance for this server, please use {EditOwnWatcherCmd.CommandId} to edit it.\nOr create a new one with ",
                ephemeral: true);
            return;
        }

        //TODO Add a button to trigger an ephermal test action, so the user can try the new watcher out.
        await commandArguments.RespondAsync("Created a new watcher.");
    }

    private void ReadOptions(SocketSlashCommand cmdArgument,
        out string gameName, out ulong channelTarget, out string message, out string steamId,
        out bool updatePlayerCount)
    {
        gameName = "";
        channelTarget = 0;
        message = "";
        steamId = "";
        updatePlayerCount = false;

        foreach (var optionData in cmdArgument.Data.Options)
        {
            switch (optionData.Name)
            {
                case GameName:
                    gameName = (string)optionData.Value;
                    break;
                case ChannelToInteractWith:
                    channelTarget = (ulong)optionData.Value;
                    break;
                case ChannelMessage:
                    message = (string)optionData.Value;
                    break;
                case HosterSteamId:
                    steamId = (string)optionData.Value;
                    break;
                case UpdatePlayerCount:
                    updatePlayerCount = (bool)optionData.Value;
                    break;
            }
        }
    }
}