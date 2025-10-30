using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BLL;

public class ConfInSession
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [ForeignKey(nameof(GameSession))]
    public Guid GameSessionId { get; set; }
    public GameSession GameSession { get; set; } = null!;

    [ForeignKey("InPlayConf")]
    public string InPlayConfId { get; set; } = "";
    [Required]
    public InPlayConf InPlayConf { get; set; } = null!;
}
