using System.Text.Json.Serialization;

namespace BLL;

public class GameSession
{
    public string Name { get; set; } = "New Game";
    public GameConfiguration Config { get; set; } = new GameConfiguration();
    
    [JsonIgnore] 
    public string? SourceFileName { get; set; } = null; // Track loaded save file
    
    [JsonIgnore] //Ignore 2D array for JSON
    public ECellState[,] Board { get; set; }
    
    public ECellState[] SerializedBoard
    {
        get => BoardSerializationHelper.Flatten(Board);
        set => Board = BoardSerializationHelper.Reconstruct(value, Config.BoardWidth, Config.BoardHeight);
    }
    public int CurrentPlayer { get; set; } = 1;
    public bool IsFinished { get; set; } = false;
    public int MoveCount { get; set; } = 0;
    public int? Winner { get; set; }

    public GameSession(GameConfiguration? config = null, string name = "New Game")
    {
        Config = config ?? new GameConfiguration();
        Name = name;
        Board = new ECellState[Config.BoardWidth, Config.BoardHeight];
    }
    
}