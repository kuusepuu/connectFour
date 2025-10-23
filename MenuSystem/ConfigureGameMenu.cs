using BLL;
using DataAccessLayer;

namespace MenuSystem
{
    public class ConfigureGameMenu
    {
        private const int MinWidth = 4;
        private const int MaxWidth = 70;
        private const int MinHeight = 4;
        private const int MaxHeight = 70;

        public static Menu Create(GameConfiguration config)
        {
            var menu = new Menu("Configure Game", EMenuLevel.Deep);

            // --- Change Config Name ---
            menu.AddMenuItem("", () =>
            {
                Console.Clear();
                Console.WriteLine("Enter new configuration name:");
                Console.Write("> ");
                var newName = Console.ReadLine()?.Trim();

                if (string.IsNullOrEmpty(newName))
                {
                    Console.WriteLine("Name cannot be empty. Press any key...");
                    Console.ReadKey(true);
                }
                else
                {
                    config.Name = newName;
                    Console.WriteLine($"Configuration name set to: {config.Name}");
                    Console.ReadKey(true);
                }

                RefreshMenu(menu, config);
                return "";
            });

            // --- Player Colors ---
            menu.AddMenuItem("", () =>
            {
                PlayerColorMenu.Create(config).Run();
                RefreshMenu(menu, config);
                return "";
            });

            // --- Board Width ---
            menu.AddMenuItem("", () =>
            {
                int width = ArrowAdjust(config.BoardWidth, MinWidth, MaxWidth, "Board Width");
                config.BoardWidth = width;
                AdjustWinCondition(config);
                RefreshMenu(menu, config);
                return "";
            });

            // --- Board Height ---
            menu.AddMenuItem("", () =>
            {
                int height = ArrowAdjust(config.BoardHeight, MinHeight, MaxHeight, "Board Height");
                config.BoardHeight = height;
                AdjustWinCondition(config);
                RefreshMenu(menu, config);
                return "";
            });

            // --- Win Condition ---
            menu.AddMenuItem("", () =>
            {
                int maxWin = Math.Min(config.BoardWidth, config.BoardHeight);
                int win = ArrowAdjust(config.WinCondition, 3, maxWin, "Win Condition");
                config.WinCondition = win;
                RefreshMenu(menu, config);
                return "";
            });

            // --- Cylindrical toggle ---
            menu.AddMenuItem("", () =>
            {
                config.IsCylindrical = !config.IsCylindrical;
                RefreshMenu(menu, config);
                return "";
            });

            // --- Save Configuration ---
            menu.AddMenuItem("", () =>
            {
                var repo = new ConfigRepositoryJson();
                try
                {
                    var id = repo.Save(config);
                    Console.WriteLine($"✅ Saved as: {id}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Failed to save: {ex.Message}");
                }
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey(true);
                RefreshMenu(menu, config);
                return "";
            });

            RefreshMenu(menu, config);
            return menu;
        }

        private static void RefreshMenu(Menu menu, GameConfiguration config)
        {
            menu.UpdateMenuItem(0, $"Change Configuration Name (current: {config.Name})");
            menu.UpdateMenuItem(1, "Change Player Colors");
            menu.UpdateMenuItem(2, $"Set Board Width (current: {config.BoardWidth})");
            menu.UpdateMenuItem(3, $"Set Board Height (current: {config.BoardHeight})");
            var maxWin = Math.Min(config.BoardWidth, config.BoardHeight);
            menu.UpdateMenuItem(4, $"Set Win Condition (current: {config.WinCondition}, range: 3-{maxWin})");
            menu.UpdateMenuItem(5, $"Cylindrical Board: {(config.IsCylindrical ? "ON" : "OFF")}");
            menu.UpdateMenuItem(6, $"Save Configuration (name: {config.Name})");
        }

        private static void AdjustWinCondition(GameConfiguration config)
        {
            int maxWin = Math.Min(config.BoardWidth, config.BoardHeight);
            if (config.WinCondition > maxWin)
                config.WinCondition = maxWin;
        }

        private static int ArrowAdjust(int value, int min, int max, string label)
        {
            bool selecting = true;
            Console.CursorVisible = false;

            while (selecting)
            {
                Console.Clear();
                Console.WriteLine($"=== Adjust {label} ===\n");
                Console.WriteLine("Use ← → arrows to change, Enter to confirm.\n");
                Console.WriteLine($"Current {label}: {value}");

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
}
