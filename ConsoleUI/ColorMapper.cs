using BLL;
namespace ConsoleUI;

public class ColorMapper
{
    public static ConsoleColor ToConsoleColor(EPlayerColors color)
    {
        return color switch
        {
            EPlayerColors.Red => ConsoleColor.Red,
            EPlayerColors.Blue => ConsoleColor.Blue,
            EPlayerColors.Green => ConsoleColor.Green,
            EPlayerColors.Yellow => ConsoleColor.Yellow,
            EPlayerColors.Cyan => ConsoleColor.Cyan,
            EPlayerColors.Magenta => ConsoleColor.Magenta,
            _ => ConsoleColor.White
        };
    }
}