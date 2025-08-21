using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TtsWatcherDiscordBot.Services.Discord;

namespace TtsWatcherDiscordBot.Database.DbModels;

[Table("BotUser")]
public class BotUserModel
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    [MaxLength]
    public string ServerId { get; set; }
    
    [ForeignKey(nameof(DiscordServerModel.ServerId))]
    public DiscordServerModel ServerModel { get; set; }
}