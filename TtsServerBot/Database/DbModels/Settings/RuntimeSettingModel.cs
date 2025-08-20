using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TtsServerBot.Database.DbModels.Settings;

[Table("RuntimeSettings")]
public class RuntimeSettingModel
{
    [Key]
    public string DiscordServerId { get; set; }
}