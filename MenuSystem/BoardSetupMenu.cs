using BLL;

namespace MenuSystem;

public class BoardSetupMenu
{
    private const int MinWidth = 4;
    private const int MaxWidth = 70;
    private const int MinHeight = 4;
    private const int MaxHeight = 70;

    public static Menu Create()
    {
        var menu = new Menu("Board Setup", EMenuLevel.Deep);

        // Board Width
        menu.AddMenuItem("", () =>
        {
            int width = ArrowAdjust(GameState.CurrentConfig.BoardWidth, MinWidth, MaxWidth, "Board Width");
            GameState.CurrentConfig.BoardWidth = width;
            AdjustWinCondition();
            RefreshMenu(menu);
            return "";
        });

        // Board Height
        menu.AddMenuItem("", () =>
        {
            int height = ArrowAdjust(GameState.CurrentConfig.BoardHeight, MinHeight, MaxHeight, "Board Height");
            AdjustWinCondition();
            GameState.CurrentConfig.BoardHeight = height;
            RefreshMenu(menu);
            return "";
        });

        // Win Condition
        menu.AddMenuItem("", () =>
        {
            int maxWin = Math.Min(GameState.CurrentConfig.BoardWidth, GameState.CurrentConfig.BoardHeight);
            int win = ArrowAdjust(GameState.CurrentConfig.WinCondition, 3, maxWin, "Win Condition");
            GameState.CurrentConfig.WinCondition = win;
            RefreshMenu(menu);
            return "";
        });

        // Cylindrical toggle
        menu.AddMenuItem("", () =>
        {
            GameState.CurrentConfig.IsCylindrical = !GameState.CurrentConfig.IsCylindrical;
            RefreshMenu(menu);
            return "";
        });
        
        RefreshMenu(menu);
        return menu;
    }

    private static void RefreshMenu(Menu menu)
    {
        menu.UpdateMenuItem(0, $"Set Board Width (current: {GameState.CurrentConfig.BoardWidth})");
        menu.UpdateMenuItem(1, $"Set Board Height (current: {GameState.CurrentConfig.BoardHeight})");
        menu.UpdateMenuItem(2, $"Set Win Condition (current: {GameState.CurrentConfig.WinCondition})");
        menu.UpdateMenuItem(3, $"Cylindrical Board: {(GameState.CurrentConfig.IsCylindrical ? "ON" : "OFF")}");
    }

    private static void AdjustWinCondition()
    {
        int maxWin = Math.Min(GameState.CurrentConfig.BoardWidth, GameState.CurrentConfig.BoardHeight);
        if (GameState.CurrentConfig.WinCondition > maxWin)
            GameState.CurrentConfig.WinCondition = maxWin;
    }

    // Generic arrow-based adjuster
    private static int ArrowAdjust(int value, int min, int max, string label)
    {
        bool selecting = true;
        Console.CursorVisible = false;

        while (selecting)
        {
            Console.Clear();
            Console.WriteLine($"=== Adjust {label} ===\n");
            Console.WriteLine($"Use Left/Right arrows to change, Enter to confirm.");
            Console.WriteLine($"\nCurrent {label}: {value}");

            var key = Console.ReadKey(true).Key;

            switch (key)
            {
                case ConsoleKey.LeftArrow:
                    if (value > min) value--;
                    break;
                case ConsoleKey.RightArrow:
                    if (value < max) value++;
                    break;
                case ConsoleKey.Enter:
                    selecting = false;
                    break;
            }
        }
        return value;
    }
}
