using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace BLL;

public class GameSession: BaseEntity
{
    //TODO: maibe add move count and/or is finished/winner to the name
    public string Name { get; set; }
    [NotMapped]
    public GameConfiguration Config { get; set; }
    
    [NotMapped]
    [JsonIgnore] 
    public string? SourceFileName { get; set; } = null; // Track loaded save file
    
    [JsonIgnore] 
    public string? InPlayConfId { get; set; }  // FK to InPlayConf
    [JsonIgnore] 
    public InPlayConf? InPlayConf { get; set; }  // Navigation property
    
    [NotMapped]
    [JsonIgnore] //Ignore 2D array for JSON
    public ECellState[,] Board { get; set; }
    
    // --- plain persisted serialized board (no reconstruction here!) ---
    public ECellState[] SerializedBoard { get; set; } = Array.Empty<ECellState>();

    public int CurrentPlayer { get; set; } = 1;
    public bool IsFinished { get; set; } = false;
    public int MoveCount { get; set; } = 0;
    public int? Winner { get; set; }

    // --- Helpers for repositories ---
    public ECellState[] ToFlatBoard() => BoardSerializationHelper.Flatten(Board);

    public void ToFlatBoardJson()
    {
        SerializedBoard = BoardSerializationHelper.Flatten(Board);
    }

    public void RestoreBoardFromFlat(ECellState[] flat, int width, int height)
    {
        Board = BoardSerializationHelper.Reconstruct(flat, width, height);
    }

    
    // Parameterless constructor for EF
    public GameSession()
    {
        Board = new ECellState[7, 6]; // default size
        Config = new GameConfiguration();
        Name = Config.ToString();
    }
    
    public GameSession(GameConfiguration? config = null)
    {
        Config = config ?? new GameConfiguration();
        Name = Config.ToString();
        Board = new ECellState[Config.BoardWidth, Config.BoardHeight];
    }
    
}