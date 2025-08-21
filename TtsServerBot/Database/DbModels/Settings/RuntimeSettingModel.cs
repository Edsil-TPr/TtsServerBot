using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TtsWatcherDiscordBot.Database.DbModels.Settings;

[Table("RuntimeSettings")]
public class RuntimeSettingModel
{
    [Key]
    public ulong DiscordServerId { get; set; }
}