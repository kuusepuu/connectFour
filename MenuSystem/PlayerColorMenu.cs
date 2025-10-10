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
        RebuildMenuItems(menu);
        return menu;
    }

    private static void RebuildMenuItems(Menu menu)
    {
        menu.AddMenuItem("1", $"Player 1 Color (current: {MenuState.CurrentConfig.Player1Color})", () =>
        {
            MenuState.CurrentConfig.Player1Color = ChooseColor("Player 1");
            menu.UpdateMenuItem("1", $"Player 1 Color (current: {MenuState.CurrentConfig.Player1Color})");
            return "";
        });

        menu.AddMenuItem("2", $"Player 2 Color (current: {MenuState.CurrentConfig.Player2Color})", () =>
        {
            MenuState.CurrentConfig.Player2Color = ChooseColor("Player 2");
            menu.UpdateMenuItem("2", $"Player 2 Color (current: {MenuState.CurrentConfig.Player2Color})");
            return "";
        });
    }

    private static ConsoleColor ChooseColor(string playerName)
    {
        Console.Clear();
        Console.WriteLine($"Choose color for {playerName}:");
        Console.WriteLine("----------------------");

        for (int i = 0; i < AvailableColors.Length; i++)
        {
            Console.ForegroundColor = AvailableColors[i];
            Console.WriteLine($"{i + 1}) {AvailableColors[i]}");
        }
        Console.ResetColor();

        int choice;
        do
        {
            Console.Write("Enter your choice (1–{0}): ", AvailableColors.Length);
            var input = Console.ReadLine();

            if (int.TryParse(input, out choice) && choice >= 1 && choice <= AvailableColors.Length)
                break;

            Console.WriteLine("Invalid choice, try again!");
        } while (true);

        var selectedColor = AvailableColors[choice - 1];

        // Prevent duplicate colors
        if (playerName == "Player 1" && selectedColor == MenuState.CurrentConfig.Player2Color ||
            playerName == "Player 2" && selectedColor == MenuState.CurrentConfig.Player1Color)
        {
            Console.WriteLine("That color is already taken! Press any key to pick again...");
            Console.ReadKey();
            return ChooseColor(playerName); // recursive re-pick
        }

        return selectedColor;
    }
}