using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using System.Text;

namespace BLL;

//should probably move to somewhere else, check if i cant just add stuff to gameconf
public class InPlayConf
{
    [Key]
    public string Id { get; set; } = ""; // hash of snapshot JSON
    public int BoardWidth { get; set; }
    public int BoardHeight { get; set; }
    public int WinCondition { get; set; }
    public bool IsCylindrical { get; set; }
    public EPlayerColors Player1Color { get; set; }
    public EPlayerColors Player2Color { get; set; }
    public EPlayerType P1Type { get; set; }
    public EPlayerType P2Type { get; set; }
    public ICollection<GameSession> GameSessions { get; set; } = new List<GameSession>();

    public static InPlayConf FromConfig(GameConfiguration conf)
    {
        var snapshot = new InPlayConf
        {
            Id = conf.HashId,
            BoardWidth = conf.BoardWidth,
            BoardHeight = conf.BoardHeight,
            WinCondition = conf.WinCondition,
            IsCylindrical = conf.IsCylindrical,
            Player1Color = conf.Player1Color,
            Player2Color = conf.Player2Color,
            P1Type = conf.P1Type,
            P2Type = conf.P2Type,
        };
        return snapshot;
    }
}