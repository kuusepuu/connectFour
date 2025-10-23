namespace MenuSystem;
using BLL;
using DataAccessLayer;

public class DataMenus
{
    public static Menu CreateConfigMenu()
    {
        var configRepo = new ConfigRepositoryJson();
        var menu = new Menu("Configuration Manager", EMenuLevel.First);

        menu.AddMenuItem("List Configurations", () =>
        {
            var configs = configRepo.List();
            Console.Clear();
            Console.WriteLine("Available Configurations:\n");
            if (configs.Count == 0)
                Console.WriteLine("  (none found)");
            else
                for (int i = 0; i < configs.Count; i++)
                    Console.WriteLine($"  {i + 1}. {configs[i]}");
            Console.ReadKey();
            return "";
        });

        menu.AddMenuItem("Create Default Config", () =>
        {
            var config = new GameConfiguration();
            configRepo.Save(config);
            return "";
        });

        menu.AddMenuItem("Delete Config", () =>
        {
            Console.Write("Enter config name to delete (without .json): ");
            var id = Console.ReadLine()?.Trim();
            if (!string.IsNullOrEmpty(id))
                configRepo.Delete(id);
            return "";
        });

        return menu;
    }

    public static Menu CreateSessionMenu()
    {
        var sessionRepo = new SessionRepositoryJson();
        var menu = new Menu("Game Session Manager", EMenuLevel.First);

        menu.AddMenuItem("List Saves", () =>
        {
            var saves = sessionRepo.List();
            Console.Clear();
            Console.WriteLine("Saved Games:\n");
            if (saves.Count == 0)
                Console.WriteLine("  (no saves found)");
            else
                for (int i = 0; i < saves.Count; i++)
                    Console.WriteLine($"  {i + 1}. {saves[i]}");
            Console.ReadKey();
            return "";
        });

        menu.AddMenuItem("Delete Save", () =>
        {
            Console.Write("Enter save name to delete (without .json): ");
            var id = Console.ReadLine()?.Trim();
            if (!string.IsNullOrEmpty(id))
                sessionRepo.Delete(id);
            return "";
        });

        return menu;
    }
}