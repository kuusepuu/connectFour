using BLL;
namespace ConsoleUI;

public class ColorMapper
{
    public static ConsoleColor ToConsoleColor(string color)
    {
        return color.ToLower() switch
        {
            "red" => ConsoleColor.Red,
            "blue" => ConsoleColor.Blue,
            "green" => ConsoleColor.Green,
            "yellow" => ConsoleColor.Yellow,
            "cyan" => ConsoleColor.Cyan,
            "magenta" => ConsoleColor.Magenta,
            "white" => ConsoleColor.White,
            _ => ConsoleColor.Gray
        };
    }
}