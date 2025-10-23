using System.Text.Json.Serialization;

namespace BLL;

public class GameConfiguration
{

    public string Name { get; set; } = "Classic 7x6";
    
    [JsonIgnore]
    public string? SourceFileName { get; set; } = null;
    public int BoardWidth { get; set; } = 7;
    public int BoardHeight { get; set; } = 6;
    public int WinCondition { get; set; } = 4;
    public bool IsCylindrical { get; set; } = false;

    public EPlayerType P1Type { get; set; } = EPlayerType.Human;
    public EPlayerType P2Type { get; set; } = EPlayerType.Human;

    public ConsoleColor Player1Color { get; set; } = ConsoleColor.Red;
    public ConsoleColor Player2Color { get; set; } = ConsoleColor.Blue;

    public GameConfiguration() { }

    public GameConfiguration(string name, int width, int height, int winCondition, bool isCylindrical = false)
    {
        Name = name;
        BoardWidth = width;
        BoardHeight = height;
        WinCondition = winCondition;
        IsCylindrical = isCylindrical;
    }

    public override string ToString()
    {
        return $"{Name}: {BoardWidth}x{BoardHeight}, Win {WinCondition}" + (IsCylindrical ? " (Cylindrical)" : "");
    }
    
}