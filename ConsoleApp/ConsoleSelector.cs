namespace ConsoleApp;

// Now unimportant might need later so wont be deleted
public class ConsoleSelector
{
    /// <summary>
        /// Lets the user select one item from a list using arrow keys.
        /// Returns the selected ID, or null if the user cancels with ESC/X.
        /// </summary>
        public static string? SelectFromList(List<(string id, string description)> items, string title)
        {
            if (items == null || items.Count == 0)
            {
                Console.WriteLine("No items available.");
                Console.ReadKey(true);
                return null;
            }

            int index = 0;
            Console.CursorVisible = false;

            while (true)
            {
                Console.Clear();
                Console.WriteLine($"=== {title} ===\n");
                Console.WriteLine("Use ↑/↓ to move, Enter to select, or Esc/X to cancel.\n");

                for (int i = 0; i < items.Count; i++)
                {
                    if (i == index)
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
                        index = (index == 0) ? items.Count - 1 : index - 1;
                        break;
                    case ConsoleKey.DownArrow:
                        index = (index + 1) % items.Count;
                        break;
                    case ConsoleKey.Enter:
                        Console.CursorVisible = true;
                        return items[index].id;
                    case ConsoleKey.Escape:
                    case ConsoleKey.X:
                        Console.CursorVisible = true;
                        return null;
                }
            }
        }
}