using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace BLL;

public class GameConfiguration: BaseEntity
{
    // made set public for json deserilization, think should it be public or make it private again
    //and just add recompute hash into load or something
    public string HashId { get; set; } = string.Empty;
    
    [JsonIgnore] [NotMapped]
    public string? SourceFileName { get; set; } = null;
    public int BoardWidth { get; set; } = 7;
    public int BoardHeight { get; set; } = 6;
    public int WinCondition { get; set; } = 4;
    public bool IsCylindrical { get; set; } = false;

    public EPlayerType P1Type { get; set; } = EPlayerType.Human;
    public EPlayerType P2Type { get; set; } = EPlayerType.Human;

    public string Player1Color { get; set; } = new("Red");
    public string Player2Color { get; set; } = new("Blue");
    
    [NotMapped] [JsonIgnore]
    public string ShortId => $"{(IsCylindrical ? "Cyl" : "Classic")}-{BoardWidth}x{BoardHeight}-win{WinCondition}";

    public GameConfiguration()
    {
        
    }

    public GameConfiguration(int width, int height, int winCondition, bool isCylindrical = false)
    {
        BoardWidth = width;
        BoardHeight = height;
        WinCondition = winCondition;
        IsCylindrical = isCylindrical;
        
    }

    public override string ToString()
    {
        return  (IsCylindrical ? "(Cylindrical) " : "Classic ") + $"{BoardWidth}x{BoardHeight}, Win {WinCondition}, ({Player1Color}) {P1Type} vs ({Player2Color}) {P2Type}";
    }

    public void RecomputeHash()
    {
        HashId = Hashing.CustomComputeHash(this);
    }

    public void ClearHash()
    {
        HashId = string.Empty;
    }

    public void CopyFrom(GameConfiguration src)
    {
        if (src == null) return;
    
        foreach (var prop in typeof(GameConfiguration).GetProperties())
        {
            if (prop.CanRead && prop.CanWrite)
            {
                var value = prop.GetValue(src);
                prop.SetValue(this, value);
            }
        }
    }
    
}