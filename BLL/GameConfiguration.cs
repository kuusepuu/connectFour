namespace BLL;

public class GameConfiguration
{

    // Board setup
    public int BoardWidth { get; set; } = 7;
    public int BoardHeight { get; set; } = 6;
    public int WinCondition { get; set; } = 4;
    public bool IsCylindrical { get; set; } = false;

    // Players
    public EPlayerType P1Type { get; set; } = EPlayerType.Human;
    public EPlayerType P2Type { get; set; } = EPlayerType.Human;

    // Colors
    public ConsoleColor Player1Color { get; set; } = ConsoleColor.Red;
    public ConsoleColor Player2Color { get; set; } = ConsoleColor.Blue;

    // Game specs
    //default
    public GameConfiguration() { }
    
    //constructor overload
    public GameConfiguration(int width, int height, int winCondition)
    {
        BoardWidth = width;
        BoardHeight = height;
        WinCondition = winCondition;
    }
    
}