using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TtsDatabase.Database.DatabaseModels;

[Table("ManagedGuilds")]
public class ManagedGuildModel
{
    [Key]
    public ulong GuildId { get; set; }
    
    public string ServerName { get; set; }
    
    public ICollection<WatcherEditPermissionModel> GuildPermissions { get; set; }
    public ICollection<WatchFilterModel> GuildFilters { get; set; }
}