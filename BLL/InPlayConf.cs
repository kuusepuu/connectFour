using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using System.Text;

namespace BLL;

//should probably move to somewhere else, check if i cant just add stuff to gameconf
public class InPlayConf
{
    [Key]
    public string Id { get; set; } = ""; // hash of snapshot JSON

    public string Name { get; set; } = "";

    public int BoardWidth { get; set; }
    public int BoardHeight { get; set; }
    public int WinCondition { get; set; }
    public bool IsCylindrical { get; set; }
    public string Player1Color { get; set; } = "";
    public string Player2Color { get; set; } = "";
    public EPlayerType P1Type { get; set; }
    public EPlayerType P2Type { get; set; }
    public ICollection<GameSession> GameSessions { get; set; } = new List<GameSession>();

    //Optional link to master config
    //public Guid? ConfigurationId { get; set; }
    //public GameConfiguration? Configuration { get; set; }

    public static string ComputeHash(GameConfiguration conf)
    {
        var json = System.Text.Json.JsonSerializer.Serialize(conf);
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(json));
        return Convert.ToHexString(bytes);
    }

    public static InPlayConf FromConfig(GameConfiguration conf)
    {
        var snapshot = new InPlayConf
        {
            Id = ComputeHash(conf),
            Name = conf.Name,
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