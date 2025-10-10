using BLL;

namespace MenuSystem;

public class PlayerColorMenu
{
    private static readonly ConsoleColor[] AvailableColors =
    {
        ConsoleColor.Red,
        ConsoleColor.Yellow,
        ConsoleColor.Green,
        ConsoleColor.Blue,
        ConsoleColor.Cyan,
        ConsoleColor.Magenta,
        ConsoleColor.White
    };

    public static Menu Create()
    {
        var menu = new Menu("Player Color Setup", EMenuLevel.Deep);

        // Add menu items with placeholder labels; will be updated immediately
        menu.AddMenuItem("", () =>
        {
            GameState.CurrentConfig.Player1Color = ChooseColor("Player 1");
            menu.UpdateMenuItem(0, $"Player 1 Color (current: {GameState.CurrentConfig.Player1Color})");
            return "";
        });

        menu.AddMenuItem("", () =>
        {
            GameState.CurrentConfig.Player2Color = ChooseColor("Player 2");
            menu.UpdateMenuItem(1, $"Player 2 Color (current: {GameState.CurrentConfig.Player2Color})");
            return "";
        });

        // Initialize the labels with current values
        menu.UpdateMenuItem(0, $"Player 1 Color (current: {GameState.CurrentConfig.Player1Color})");
        menu.UpdateMenuItem(1, $"Player 2 Color (current: {GameState.CurrentConfig.Player2Color})");

        return menu;
    }

    private static ConsoleColor ChooseColor(string playerName)
    {
        ConsoleColor takenColor = playerName == "Player 1" 
            ? GameState.CurrentConfig.Player2Color 
            : GameState.CurrentConfig.Player1Color;

        // Filter available colors to exclude the one already taken
        var selectableColors = AvailableColors.Where(c => c != takenColor).ToArray();
        int selectedIndex = 0;
        Console.CursorVisible = false;

        while (true)
        {
            Console.Clear();
            Console.WriteLine($"Choose color for {playerName}:\n");

            // Show selectable colors
            for (int i = 0; i < selectableColors.Length; i++)
            {
                Console.ForegroundColor = selectableColors[i];
                if (i == selectedIndex)
                    Console.WriteLine($"> {selectableColors[selectedIndex]}");
                else
                {
                    Console.WriteLine($"  {selectableColors[i]}");
                }
            }

            Console.ResetColor();

            var key = Console.ReadKey(true).Key;

            switch (key)
            {
                case ConsoleKey.UpArrow:
                    selectedIndex = (selectedIndex == 0) ? selectableColors.Length - 1 : selectedIndex - 1;
                    break;
                case ConsoleKey.DownArrow:
                    selectedIndex = (selectedIndex == selectableColors.Length - 1) ? 0 : selectedIndex + 1;
                    break;
                case ConsoleKey.Enter:
                    return selectableColors[selectedIndex];
            }
        }
    }

}