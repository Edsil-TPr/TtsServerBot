using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TtsDatabase.Database.DatabaseModels;

[Table("EditPermission")]
public class WatcherEditPermissionModel
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public ulong Id { get; set; }

    public ulong UserId { get; set; }
    public ulong RoleId { get; set; }
    public string Description { get; set; }
    public PermissionLevel PermissionLevel { get; set; }

    public ulong GuildId { get; set; }
    [ForeignKey(nameof(GuildId))] public ManagedGuildModel Guild { get; set; }
}

public enum PermissionLevel
{
    None = -1,
    EditOwn = 0,
    Admin = 1
}