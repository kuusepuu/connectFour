namespace ConsoleApp;
using BLL;
using ConsoleUI;
    
    public static class ConsoleColorSelector
    {
        /// <summary>
        /// Console-specific method to select a color for a player using arrow keys.
        /// </summary>
        public static EPlayerColors ChooseColor(GameConfiguration config, int playerNumber)
        {
            var availableColors = ColorConfigurator.GetAvailableColors(config, playerNumber).ToArray();
            int selectedIndex = 0;
            Console.CursorVisible = false;

            while (true)
            {
                Console.Clear();
                Console.WriteLine($"Choose color for Player {playerNumber}:\n");

                for (int i = 0; i < availableColors.Length; i++)
                {
                    Console.ForegroundColor = ColorMapper.ToConsoleColor(availableColors[i]);

                    if (i == selectedIndex)
                        Console.Write("> ");
                    else
                        Console.Write("  ");

                    Console.WriteLine(availableColors[i]);
                }
                Console.ResetColor();

                var key = Console.ReadKey(true).Key;
                switch (key)
                {
                    case ConsoleKey.UpArrow:
                        selectedIndex = (selectedIndex == 0) ? availableColors.Length - 1 : selectedIndex - 1;
                        break;
                    case ConsoleKey.DownArrow:
                        selectedIndex = (selectedIndex == availableColors.Length - 1) ? 0 : selectedIndex + 1;
                        break;
                    case ConsoleKey.Enter:
                        return availableColors[selectedIndex];
                }
            }
        }
    }
