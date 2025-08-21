using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TtsWatcherDiscordBot.Database.DbModels;

[Table("DiscordServer")]
public class DiscordServerModel
{
    [Key]
    public string ServerId { get; set; }
    
}