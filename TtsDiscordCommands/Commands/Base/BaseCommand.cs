using Discord;
using Discord.WebSocket;
using TtsDatabase.Database.DatabaseModels;
using TtsDiscordCommands.Manager;

namespace TtsDiscordCommands.Commands.Base;

public abstract class BaseCommand<TCommand, TCommandArg> : IBaseCommand
    where TCommand : ApplicationCommandProperties
    where TCommandArg : SocketCommandBase
{
    protected BaseCommand(string commandName)
    {
        DiscordCommandManager.RegisterBaseCommand(commandName, this);
    }

    public abstract TCommand GetCommand();
    public abstract Task RunCommand(TCommandArg commandArguments);

    public virtual async Task Register(DiscordSocketClient client, ulong? guildId = null,
        bool developmentRegistry = false)
    {
        if (guildId != null)
        {
            var guild = client.GetGuild(guildId ?? throw new NullReferenceException());
            await guild.CreateApplicationCommandAsync(GetCommand());
            return;
        }

        foreach (var guild in client.Guilds)
        {
            await guild.CreateApplicationCommandAsync(GetCommand());
        }
    }

    public virtual Task RunObjectCommand(object argument)
    {
        if (argument is TCommandArg arg)
            return RunCommand(arg);

        throw new ArgumentException($"the given argument {argument} is not a {typeof(TCommandArg)}!");
    }

    protected Task GuildInsufficientPermAdmin(SocketInteraction interaction, out bool hasPermission)
    {
        hasPermission = GuildCheckAdminPermission(interaction);
        if (!hasPermission)
        {
            return interaction.RespondAsync($"Insufficient permissions!", ephemeral: true);
        }

        return Task.CompletedTask;
    }

    protected Task GuildInsufficientPermBase(SocketInteraction interaction, out bool hasPermission)
    {
        hasPermission = GuildCheckAdminPermission(interaction);
        if (hasPermission)
        {
            return interaction.RespondAsync($"Insufficient permissions!", ephemeral: true);
        }

        return Task.CompletedTask;
    }

    protected bool GuildCheckAdminPermission(SocketInteraction interaction) =>
        GuildManager.Instance.CheckGuildPermission(interaction, PermissionLevel.Admin);

    protected bool GuildCheckBasePermission(SocketInteraction interaction) =>
        GuildManager.Instance.CheckGuildPermission(interaction, PermissionLevel.EditOwn);
}

public abstract class GlobalBaseCommand<TCommand, TCommandArg> : BaseCommand<TCommand, TCommandArg>
    where TCommand : ApplicationCommandProperties
    where TCommandArg : SocketCommandBase
{
    protected GlobalBaseCommand(string commandName) : base(commandName)
    {
    }

    public override Task Register(DiscordSocketClient client, ulong? guildId = null,
        bool developmentRegistry = false)
    {
        if (developmentRegistry)
            return client.CreateGlobalApplicationCommandAsync(GetCommand());

        return Task.CompletedTask;
    }
}

public interface IBaseCommand
{
    /// <summary>
    /// Register the bot commands.
    /// </summary>
    /// <param name="client"></param>
    /// <param name="guildId">The single guild id, that needs command registration.</param>
    /// <param name="developmentRegistry">Used for updating global commands in development.</param>
    Task Register(DiscordSocketClient client, ulong? guildId = null, bool developmentRegistry = false);

    Task RunObjectCommand(object argument);
}