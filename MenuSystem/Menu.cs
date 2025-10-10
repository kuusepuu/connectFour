namespace MenuSystem;

public class Menu
{
    private string Title {get; set;}
    private Dictionary<string, MenuItem> MenuItems {get; set;} = new ();
    private List<string> CustomKeys { get; set; } = new();
    private List<string> ReservedKeys { get; set; } = new();
    private EMenuLevel Level {get; set;}

        public Menu(string title, EMenuLevel level)
    {
        Title = title;
        Level = level;
        AddReservedItems(level);
        
    }

    private void AddReservedItems(EMenuLevel level)
    {
        var reservedItems = level switch
        {
            EMenuLevel.Root => new Dictionary<string, string>
            {
                { MenuConstants.ExitKey, MenuConstants.ExitValue }
            },
            EMenuLevel.First => new Dictionary<string, string>
            {
                { MenuConstants.MainMenuKey, MenuConstants.MainMenuValue },
                { MenuConstants.ExitKey, MenuConstants.ExitValue }
            },
            EMenuLevel.Deep => new Dictionary<string, string>
            {
                { MenuConstants.BackKey, MenuConstants.BackValue },
                { MenuConstants.MainMenuKey, MenuConstants.MainMenuValue },
                { MenuConstants.ExitKey, MenuConstants.ExitValue }
            },
            _ => new Dictionary<string, string>()
        };
        
        foreach (var kvp in reservedItems)
        {
            MenuItems[kvp.Key] = new MenuItem { Key = kvp.Key, Value = kvp.Value };
            ReservedKeys.Add(kvp.Key);
        }
    }

    public void AddMenuItem(string key, string value, Func<string> methodToRun)
    {
        key = key.Trim().ToLower();

        if (MenuItems.ContainsKey(key))
        {
            throw new Exception($"Menu item with the key '{key}' already exists.");
        }

        MenuItems[key] = new MenuItem
        {
            Key = key,
            Value = value,
            MethodToRun = methodToRun
        };
        CustomKeys.Add(key);
    }
    
    public void UpdateMenuItem(string key, string newValue)
    {
        if (MenuItems.ContainsKey(key))
        {
            MenuItems[key].Value = newValue;
        }
    }

    
    private IEnumerable<MenuItem> OrderedMenuItems =>
        CustomKeys.Select(k => MenuItems[k])
            .Concat(ReservedKeys.Select(k => MenuItems[k]));

    public string Run()
    {
        var menuRunning = true;
        string userChoice = "";
        string lastMessage = "";

        do
        {
            Console.Clear();
            DisplayMenu();
            
            if (!string.IsNullOrEmpty(lastMessage))
            {
                Console.WriteLine(lastMessage);
                lastMessage = "";
            }
            
            Console.WriteLine("Select option:");
            var input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                lastMessage = "Invalid input, try again!";
                continue;
            }

            userChoice = input.Trim().ToLower();

            if ((userChoice == MenuConstants.ExitKey && MenuItems.ContainsKey(MenuConstants.ExitKey)) ||
                (userChoice == MenuConstants.MainMenuKey && MenuItems.ContainsKey(MenuConstants.MainMenuKey)) ||
                (userChoice == MenuConstants.BackKey && MenuItems.ContainsKey(MenuConstants.BackKey)))
            {
                menuRunning = false;
                userChoice = userChoice == MenuConstants.BackKey ? "" : userChoice;
            }
            else if (MenuItems.ContainsKey(userChoice))
            {
                var menuItem = MenuItems[userChoice];

                if (menuItem.MethodToRun == null)
                {
                    lastMessage = $"'{menuItem.Value}' has no action.";
                }
                else
                {
                    var returnValue = menuItem.MethodToRun.Invoke()?.Trim().ToLower();

                    if (returnValue == MenuConstants.ExitKey)
                    {
                        menuRunning = false;
                        userChoice = MenuConstants.ExitKey;
                    }
                    else if (returnValue == MenuConstants.MainMenuKey && Level != EMenuLevel.Root)
                    {
                        menuRunning = false;
                        userChoice = MenuConstants.MainMenuKey;
                    }
                }
            }
            else
            {
                lastMessage = "Unknown option, try again!";
            }

            Console.WriteLine();
        } while (menuRunning);

        return userChoice;
    }

    public void DisplayMenu()
    {
        Console.WriteLine(Title);
        Console.WriteLine("--------------------");
        foreach (var item in OrderedMenuItems)
        {
            Console.WriteLine(item);
        }
    }
}