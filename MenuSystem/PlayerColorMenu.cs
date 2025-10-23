using BLL;

namespace MenuSystem
{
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

        public static Menu Create(GameConfiguration config)
        {
            var menu = new Menu("Player Color Setup", EMenuLevel.Deep);

            // Player 1
            menu.AddMenuItem("", () =>
            {
                config.Player1Color = ChooseColor("Player 1", config);
                menu.UpdateMenuItem(0, $"Player 1 Color (current: {config.Player1Color})");
                return "";
            });

            // Player 2
            menu.AddMenuItem("", () =>
            {
                config.Player2Color = ChooseColor("Player 2", config);
                menu.UpdateMenuItem(1, $"Player 2 Color (current: {config.Player2Color})");
                return "";
            });

            // Initialize labels
            menu.UpdateMenuItem(0, $"Player 1 Color (current: {config.Player1Color})");
            menu.UpdateMenuItem(1, $"Player 2 Color (current: {config.Player2Color})");

            return menu;
        }

        private static ConsoleColor ChooseColor(string playerName, GameConfiguration config)
        {
            ConsoleColor takenColor = playerName == "Player 1"
                ? config.Player2Color
                : config.Player1Color;

            var selectableColors = AvailableColors.Where(c => c != takenColor).ToArray();
            int selectedIndex = 0;
            Console.CursorVisible = false;

            while (true)
            {
                Console.Clear();
                Console.WriteLine($"Choose color for {playerName}:\n");

                for (int i = 0; i < selectableColors.Length; i++)
                {
                    Console.ForegroundColor = selectableColors[i];
                    if (i == selectedIndex)
                        Console.WriteLine($"> {selectableColors[selectedIndex]}");
                    else
                        Console.WriteLine($"  {selectableColors[i]}");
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
}
