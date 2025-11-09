using Discord;
using Discord.WebSocket;

namespace TtsDiscordCommands.Commands.SlashCommands.OwnWatcherCommands;

//SubCommand of the "own watcher command" to create a new watcher. 
public partial class OwnWatcherCmd
{
    public const string OwnWatcherCreateId = "create";

    public const string GameName = "game_name";
    public const string HosterSteamId = "steam_id_host";
    public const string ChannelToInteractWith = "channel_interaction_target";
    public const string ChannelMessage = "channel_message";
    public const string UpdatePlayerCount = "update_player_count";

    private SlashCommandOptionBuilder CreateOption => new SlashCommandOptionBuilder()
        .WithName(OwnWatcherCreateId)
        .WithDescription("Create a new watcher.")
        .WithType(ApplicationCommandOptionType.SubCommand)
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
            .WithType(ApplicationCommandOptionType.Boolean));
    
    public async Task CreateWatcher(SocketSlashCommand commandArguments, SocketSlashCommandDataOption optionData)
    {
        await commandArguments.DeferAsync(true);

        ReadCreatOptions(optionData,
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
        if (!await _dbService.TryCreateOwnWatcher(guildId, userId, "",
                gameName, channelTarget, message, steamId, updatePlayerCount))
        {
            await commandArguments.RespondAsync(
                $"Your user already has a watcher instance for this server, please use the {OwnWatcherEditId} subcommand to edit it.\nOr create a new one with ",
                ephemeral: true);
            
            return;
        }

        //TODO Add a button to trigger an ephermal test action, so the user can try the new watcher out.
        await commandArguments.RespondAsync("Created a new watcher.");
    }

    private void ReadCreatOptions(SocketSlashCommandDataOption optionData,
        out string gameName, out ulong channelTarget, out string message, out string steamId,
        out bool updatePlayerCount)
    {
        gameName = "";
        channelTarget = 0;
        message = "";
        steamId = "";
        updatePlayerCount = false;

        foreach (var option in optionData.Options)
        {
            switch (option.Name)
            {
                case GameName:
                    gameName = (string)option.Value;
                    break;
                case ChannelToInteractWith:
                    channelTarget = (ulong)option.Value;
                    break;
                case ChannelMessage:
                    message = (string)option.Value;
                    break;
                case HosterSteamId:
                    steamId = (string)option.Value;
                    break;
                case UpdatePlayerCount:
                    updatePlayerCount = (bool)option.Value;
                    break;
            }
        }
    }
}