namespace ConsoleApp;
using BLL;
using DataAccessLayer;

public static class ConsoleBoardSelector
{
    // Read a string from console for config name
    public static string EnterName()
    {
        Console.Clear();
        Console.WriteLine("Enter new configuration name:");
        Console.Write("> ");
        return Console.ReadLine()?.Trim() ?? "";
    }

    // Adjust numeric values with arrow keys
    public static int ArrowAdjust(int current, int min, int max, string label)
    {
        int value = current;
        Console.CursorVisible = false;
        bool selecting = true;

        while (selecting)
        {
            Console.Clear();
            Console.WriteLine($"=== Adjust {label} ===");
            Console.WriteLine("Use ← → arrows to change, Enter to confirm.\n");
            Console.WriteLine($"Current {label}: {value}");

            var key = Console.ReadKey(true).Key;
            switch (key)
            {
                case ConsoleKey.LeftArrow: if (value > min) value--; break;
                case ConsoleKey.RightArrow: if (value < max) value++; break;
                case ConsoleKey.Enter: selecting = false; break;
            }
        }

        return value;
    }
    
}
