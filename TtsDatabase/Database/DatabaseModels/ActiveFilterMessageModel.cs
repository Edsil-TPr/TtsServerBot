using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TtsDatabase.Database.DatabaseModels;


[Table("ActiveFilterMessage")]
public class ActiveFilterMessageModel
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public ulong Id { get; set; }
    
    [Required]
    public ulong ChatMessageId { get; set; }
    
    
    public bool IsPlayerCountMessage { get; set; }
    
    //Navigation
    public ulong FilterId { get; set; }
    [ForeignKey(nameof(WatchFilterModel.Id))]
    public WatchFilterModel Filter { get; set; }
}