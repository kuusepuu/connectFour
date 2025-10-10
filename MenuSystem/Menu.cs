namespace MenuSystem;

public class Menu
{
    public string Title { get; }
    public EMenuLevel Level { get; }

    private readonly List<MenuItem> _menuItems = new();
    private readonly List<MenuItem> _reservedItems = new();

    public Menu(string title, EMenuLevel level)
    {
        Title = title;
        Level = level;
        AddReservedItems(level);
    }

    public void AddMenuItem(string label, Func<string>? action)
    {
        _menuItems.Add(new MenuItem(label, action));
    }

    public void UpdateMenuItem(int index, string newLabel)
    {
        if (index < 0 || index >= _menuItems.Count) return;
        _menuItems[index] = new MenuItem(newLabel, _menuItems[index].MethodToRun);
    }

    private void AddReservedItems(EMenuLevel level)
    {
        _reservedItems.Clear();

        switch (level)
        {
            case EMenuLevel.Root:
                _reservedItems.Add(new MenuItem("Exit", () => "EXIT"));
                break;

            case EMenuLevel.First:
                _reservedItems.Add(new MenuItem("Main Menu", () => "ROOT"));
                _reservedItems.Add(new MenuItem("Exit", () => "EXIT"));
                break;

            case EMenuLevel.Deep:
                _reservedItems.Add(new MenuItem("Back", () => "BACK"));  // just exit current deep menu
                _reservedItems.Add(new MenuItem("Main Menu", () => "ROOT"));
                _reservedItems.Add(new MenuItem("Exit", () => "EXIT"));
                break;
        }
    }

    public string Run()
    {
        int selectedIndex = 0;
        bool isRunning = true;
        string returnValue = "";
        Console.CursorVisible = false;

        do
        {
            Console.Clear();
            Console.WriteLine($"=== {Title} ===\n");

            var allItems = new List<MenuItem>(_menuItems);
            allItems.AddRange(_reservedItems);

            // Draw menu
            for (int i = 0; i < allItems.Count; i++)
            {
                if (i == selectedIndex)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"> {allItems[i].Label}");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine($"  {allItems[i].Label}");
                }
            }

            var key = Console.ReadKey(true).Key;

            switch (key)
            {
                case ConsoleKey.UpArrow:
                    selectedIndex = (selectedIndex == 0) ? allItems.Count - 1 : selectedIndex - 1;
                    break;

                case ConsoleKey.DownArrow:
                    selectedIndex = (selectedIndex == allItems.Count - 1) ? 0 : selectedIndex + 1;
                    break;

                case ConsoleKey.Enter:
                    var chosenItem = allItems[selectedIndex];

                    // Invoke the action
                    var result = chosenItem.MethodToRun?.Invoke();

                    if (result == "BACK") // Back
                    {
                        if (Level == EMenuLevel.Deep)
                            isRunning = false;
                    }
                    else if (result == "ROOT" && Level != EMenuLevel.Root) // Main Menu
                    {
                        returnValue = "ROOT";
                        isRunning = false;
                    }
                    else if (result == "EXIT") // Exit program
                    {
                        returnValue = "EXIT";
                        isRunning = false;
                    }

                    break;
            }
        } while (isRunning);

        return returnValue;
    }
}
