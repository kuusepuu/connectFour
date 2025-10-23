using BLL;
using DataAccessLayer;

namespace MenuSystem
{
    public static class ManageConfigurationsMenu
    {
        /// <summary>
        /// Creates the Manage Configurations menu. Pass the current in-memory config so a "Load" replaces it.
        /// </summary>
        public static Menu Create(GameConfiguration currentConfig)
        {
            var repo = new ConfigRepositoryJson();
            var menu = new Menu("Manage Configurations", EMenuLevel.Deep);

            // List configurations (simple display)
            menu.AddMenuItem("List Configurations", () =>
            {
                var list = repo.List();
                Console.Clear();
                Console.WriteLine("Available Configurations:\n");
                if (list.Count == 0)
                    Console.WriteLine("  (none found)");
                else
                    for (int i = 0; i < list.Count; i++)
                        Console.WriteLine($"  {i + 1}. {list[i]}");
                Console.WriteLine("\nPress any key to return...");
                Console.ReadKey(true);
                return "";
            });

            // Load configuration (arrow-select)
            menu.AddMenuItem("Load Configuration", () =>
            {
                var list = repo.List();
                if (list.Count == 0)
                {
                    Console.WriteLine("No configurations available.");
                    Console.WriteLine("Press any key...");
                    Console.ReadKey(true);
                    return "";
                }

                var selected = SelectFromList(list, "Select configuration to load");
                if (selected is null) return "";

                try
                {
                    var loaded = repo.Load(selected);
                    // Copy values into currentConfig to preserve the object reference (if other code holds it)
                    CopyConfig(loaded, currentConfig);
                    currentConfig.SourceFileName = selected;
                    Console.WriteLine($"Loaded configuration: {selected}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Failed to load: {ex.Message}");
                }
                Console.WriteLine("Press any key...");
                Console.ReadKey(true);
                return "";
            });

            // Delete configuration (arrow-select + confirm)
            menu.AddMenuItem("Delete Configuration", () =>
            {
                var list = repo.List();
                if (list.Count == 0)
                {
                    Console.WriteLine("No configurations available.");
                    Console.WriteLine("Press any key...");
                    Console.ReadKey(true);
                    return "";
                }

                var selected = SelectFromList(list, "Select configuration to delete");
                if (selected is null) return "";

                repo.Delete(selected); // repo asks for confirmation
                Console.WriteLine("Press any key...");
                Console.ReadKey(true);
                return "";
            });
            
            return menu;
        }
        
        

        // Copies fields from src to dest (keeps dest reference)
        private static void CopyConfig(GameConfiguration src, GameConfiguration dest)
        {
            dest.Name = src.Name;
            dest.BoardWidth = src.BoardWidth;
            dest.BoardHeight = src.BoardHeight;
            dest.WinCondition = src.WinCondition;
            dest.IsCylindrical = src.IsCylindrical;
            dest.P1Type = src.P1Type;
            dest.P2Type = src.P2Type;
            dest.Player1Color = src.Player1Color;
            dest.Player2Color = src.Player2Color;
        }

        // Arrow-key selection helper. Returns chosen id or null if cancelled (Escape).
        private static string? SelectFromList(List<string> items, string title)
        {
            if (items == null || items.Count == 0) return null;

            int idx = 0;
            Console.CursorVisible = false;
            bool selecting = true;

            while (selecting)
            {
                Console.Clear();
                Console.WriteLine($"=== {title} ===\n");
                Console.WriteLine("Use Up/Down to move, Enter to select, X to cancel.\n");

                for (int i = 0; i < items.Count; i++)
                {
                    if (i == idx)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"> {items[i]}");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine($"  {items[i]}");
                    }
                }

                var key = Console.ReadKey(true).Key;
                switch (key)
                {
                    case ConsoleKey.UpArrow:
                        idx = (idx == 0) ? items.Count - 1 : idx - 1;
                        break;
                    case ConsoleKey.DownArrow:
                        idx = (idx == items.Count - 1) ? 0 : idx + 1;
                        break;
                    case ConsoleKey.Enter:
                        selecting = false;
                        break;
                    case ConsoleKey.X:
                        return null;
                }
            }

            return items[idx];
        }
    }
}
