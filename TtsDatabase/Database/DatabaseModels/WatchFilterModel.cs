using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TtsDatabase.Database.DatabaseModels;

[Table("WatchFilter")]
public class WatchFilterModel
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public ulong Id { get; set; }
    
    /// <summary>
    /// Either 0 or has a Discord Player ID. 
    /// </summary>
    public ulong ManagedByUserId { get; set; }
    
    /// <summary>
    /// When the watcher is managed by admins, this id is used.
    /// </summary>
    public string AdminId { get; set; }

    //Searching for values:
    [Required]
    public string SearchGameText { get; set; }
    [MaxLength(20)]
    public string SearchHostSteamId { get; set; }
    
    //Action
    /// <summary>
    /// The text chat, to write the set message.
    /// </summary>
    [Required]
    public ulong TextChatId { get; set; }
    
    /// <summary>
    /// The Text message written into the discord text channel.
    /// </summary>
    public string Message { get; set; }
    
    /// <summary>
    /// If the bot should keep track of the player count in a discord message after the original <see cref="Message"/>.
    /// </summary>
    public bool TrackingPlayerCount { get; set; }
    
    //Navigations
    public ulong GuildId { get; set; }
    [ForeignKey(nameof(GuildId))]
    public ManagedGuildModel Guild { get; set; }
    
    public ICollection<ActiveFilterMessageModel> ActiveMessages { get; set; }
    
}