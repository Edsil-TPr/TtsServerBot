using Discord;
using Discord.WebSocket;
using TtsDatabase.Services;
using TtsDiscordCommands.Commands.Base;

namespace TtsDiscordCommands.Commands.SlashCommands;

public class SetUserPermissionCmd : BaseCommand<SlashCommandProperties, SocketSlashCommand>
{
    private readonly DbService _dbService;

    public const string CommandId = "set_permission";
    public const string Description = "Sets the permission to a user or a role.";

    public const string AddUserOption = "add_user";
    public const string RemoveUserOption = "remove_user";
    public const string AddRoleOption = "add_role";
    public const string RemoveRoleOption = "remove_role";

    public SetUserPermissionCmd(DbService dbService) : base(CommandId)
    {
        _dbService = dbService;
    }

    public override SlashCommandProperties GetCommand()
    {
        var builder = new SlashCommandBuilder()
            .WithName(CommandId)
            .WithDescription(Description)
            .AddOption(new SlashCommandOptionBuilder()
                .WithName(AddUserOption)
                .WithDescription("Gives an user permission, to create their own Lobby searcher.")
                .WithType(ApplicationCommandOptionType.SubCommand)
                .AddOption("user", ApplicationCommandOptionType.User, "User to give bot permissions.", true)
                .AddOption(new SlashCommandOptionBuilder()
                    .WithName("is_admin")
                    .WithDescription("If the user is an admin, or just can edit their own watcher.")
                    .WithRequired(false)
                    .WithDefault(false)
                    .WithType(ApplicationCommandOptionType.Boolean)))
            .AddOption(new SlashCommandOptionBuilder()
                .WithName(RemoveUserOption)
                .WithDescription("Removes user permission to edit the lobby searcher.")
                .WithType(ApplicationCommandOptionType.SubCommand)
                .AddOption("user", ApplicationCommandOptionType.User, "User to remove bot permissions.", true))
            .AddOption(new SlashCommandOptionBuilder()
                .WithName(AddRoleOption)
                .WithDescription("Gives a role permission to allow bot usage.")
                .WithType(ApplicationCommandOptionType.SubCommand)
                .AddOption("role", ApplicationCommandOptionType.Role, "Role to allow bot usage.", true)
                .AddOption(new SlashCommandOptionBuilder()
                    .WithName("is_admin")
                    .WithDescription("If the role is an admin role, or just can edit their own watcher.")
                    .WithRequired(false)
                    .WithDefault(false)
                    .WithType(ApplicationCommandOptionType.Boolean)))
            .AddOption(new SlashCommandOptionBuilder()
                .WithName(RemoveRoleOption)
                .WithDescription("Removes a role permission to allow bot usage.")
                .WithType(ApplicationCommandOptionType.SubCommand)
                .AddOption("role", ApplicationCommandOptionType.Role, "Role to allow bot usage.", true));

        return builder.Build();
    }

    public override Task RunCommand(SocketSlashCommand commandArguments)
    {
        var field = commandArguments.Data.Options.FirstOrDefault();
        var id = field.Value;

        switch (field.Name)
        {
            case AddUserOption:
                return AddUser(commandArguments);
            case RemoveUserOption:
                return RemoveUser(commandArguments);
            case AddRoleOption:
                return AddRole(commandArguments);
            case RemoveRoleOption:
                return RemoveRole(commandArguments);
        }

        return Task.CompletedTask;
    }

    private async Task AddUser(SocketSlashCommand userArg)
    {
        await GuildInsufficientPermAdmin(userArg, out var value);
        if (!value) return;

        var data = userArg.Data.Options.FirstOrDefault();
        var userId = (SocketGuildUser)data.Options.ElementAt(0).Value;
        var isAdmin = (bool)data.Options.ElementAt(1).Value;
        await _dbService.AddUser(userId.Id, userArg.GuildId ?? throw new NullReferenceException(), userId.Username, isAdmin);

        await userArg.RespondAsync($"user permission set.", ephemeral:true);
    }

    private async Task RemoveUser(SocketSlashCommand userArg)
    {
        await GuildInsufficientPermAdmin(userArg, out var value);
        if (!value) return;

        var data = userArg.Data.Options.FirstOrDefault();
        var userId = (SocketGuildUser)data.Options.First().Value;
        await _dbService.RemoveUser(userId.Id, userArg.GuildId ?? throw new NullReferenceException());
        
        await userArg.RespondAsync($"user permission removed.", ephemeral:true);
    }

    private async Task AddRole(SocketSlashCommand roleArg)
    {
        await GuildInsufficientPermAdmin(roleArg, out var value);
        if (!value) return;

        var data = roleArg.Data.Options.FirstOrDefault();
        var role = (SocketRole)data.Options.ElementAt(0).Value;
        var isAdmin = (bool)data.Options.ElementAt(1).Value;
        await _dbService.AddRole(role.Id, roleArg.GuildId ?? throw new NullReferenceException(), role.Name, isAdmin);

        await roleArg.RespondAsync($"role permission set.", ephemeral:true);
    }

    private async Task RemoveRole(SocketSlashCommand roleArg)
    {
        await GuildInsufficientPermAdmin(roleArg, out var value);
        if (!value) return;

        var data = roleArg.Data.Options.FirstOrDefault();
        var role = (SocketRole)data.Options.First().Value;
        await _dbService.RemoveRole(role.Id, roleArg.GuildId ?? throw new NullReferenceException());
        
        await roleArg.RespondAsync($"role permission removed.", ephemeral:true);
    }
}