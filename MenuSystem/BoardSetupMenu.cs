namespace MenuSystem;

public class BoardSetupMenu
{
    public static Menu Create()
    {
        var menu = new Menu("Board Setup", EMenuLevel.Deep);

        // Add menu items with dummy values initially
        menu.AddMenuItem("1", "", () =>
        {
            int width = ReadInt("Enter new board width (4–20): ", 4, 70);
            MenuState.CurrentConfig.BoardWidth = width;
            
            int maxWin = Math.Min(MenuState.CurrentConfig.BoardWidth, MenuState.CurrentConfig.BoardHeight);
            if (MenuState.CurrentConfig.WinCondition > maxWin)
                MenuState.CurrentConfig.WinCondition = maxWin;
            
            RefreshMenu(menu);
            return "";
        });

        menu.AddMenuItem("2", "", () =>
        {
            int height = ReadInt("Enter new board height (4–20): ", 4, 70);
            MenuState.CurrentConfig.BoardHeight = height;
            
            int maxWin = Math.Min(MenuState.CurrentConfig.BoardWidth, MenuState.CurrentConfig.BoardHeight);
            if (MenuState.CurrentConfig.WinCondition > maxWin)
                MenuState.CurrentConfig.WinCondition = maxWin;
            
            RefreshMenu(menu);
            return "";
        });

        menu.AddMenuItem("3", "", () =>
        {
            int maxWin = Math.Min(MenuState.CurrentConfig.BoardWidth, MenuState.CurrentConfig.BoardHeight);
            int win = ReadInt($"Enter new win condition (3–{maxWin}): ", 3, maxWin);
            MenuState.CurrentConfig.WinCondition = win;
            RefreshMenu(menu);
            return "";
        });

        menu.AddMenuItem("4", "", () =>
        {
            MenuState.CurrentConfig.IsCylindrical = !MenuState.CurrentConfig.IsCylindrical;
            RefreshMenu(menu);
            return "";
        });

        // Initialize correct labels before running
        RefreshMenu(menu);

        return menu;
    }

    // Refresh existing menu’s text dynamically
    private static void RefreshMenu(Menu menu)
    {
        menu.UpdateMenuItem("1", $"Set Board Width (current: {MenuState.CurrentConfig.BoardWidth})");
        menu.UpdateMenuItem("2", $"Set Board Height (current: {MenuState.CurrentConfig.BoardHeight})");
        menu.UpdateMenuItem("3", $"Set Win Condition (current: {MenuState.CurrentConfig.WinCondition})");
        menu.UpdateMenuItem("4", $"Cylindrical Board: {(MenuState.CurrentConfig.IsCylindrical ? "ON" : "OFF")}");
    }

    private static int ReadInt(string prompt, int min, int max)
    {
        int value;
        do
        {
            Console.Write(prompt);
            var input = Console.ReadLine();
            if (int.TryParse(input, out value) && value >= min && value <= max)
                break;
            Console.WriteLine($"Please enter a number between {min} and {max}.");
        } while (true);
        return value;
    }
}