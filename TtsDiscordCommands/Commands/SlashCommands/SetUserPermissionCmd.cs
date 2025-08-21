using Discord;
using Discord.WebSocket;
using TtsDatabase.Services;
using TtsDiscordCommands.Commands.Base;

namespace TtsDiscordCommands.Commands.SlashCommands;

public class SetUserPermissionCmd : BaseCommand<SlashCommandProperties>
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
                .AddOption("user", ApplicationCommandOptionType.User, "User to give bot permissions.", true))
            .AddOption(new SlashCommandOptionBuilder()
                .WithName(RemoveUserOption)
                .WithDescription("Removes user permission to edit the lobby searcher.")
                .AddOption("user", ApplicationCommandOptionType.User, "User to remove bot permissions.", true))
            .AddOption(new SlashCommandOptionBuilder()
                .WithName(AddRoleOption)
                .WithDescription("Gives a role permission to allow bot usage.")
                .AddOption("role", ApplicationCommandOptionType.Role, "Role to allow bot usage.", true))
            .AddOption(new SlashCommandOptionBuilder()
                .WithName(RemoveRoleOption)
                .WithDescription("Removes a role permission to allow bot usage.")
                .AddOption("role", ApplicationCommandOptionType.Role, "Role to allow bot usage.", true));

        return builder.Build();
    }

    public override Task RunSlashCommandAsync(SocketSlashCommand command)
    {
        var field = command.Data.Options.FirstOrDefault();
        var id = field.Value;

        switch (field.Name)
        {
            case AddUserOption:
                break;
            case RemoveUserOption:
                break;
            case AddRoleOption:
                break;
            case RemoveRoleOption:
                break;
        }

        return Task.CompletedTask;
    }

    private Task AddUser(SocketSlashCommand user)
    {
        return Task.CompletedTask;
    }

    private Task RemoveUser(SocketSlashCommand user)
    {
        return Task.CompletedTask;
    }

    private Task AddRole(SocketSlashCommand role)
    {
        return Task.CompletedTask;
    }

    private Task RemoveRole(SocketSlashCommand role)
    {
        return Task.CompletedTask;
    }
}