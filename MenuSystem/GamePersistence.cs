namespace MenuSystem;
using BLL;
using DataAccessLayer;

public static class GamePersistence
{
    private static readonly SessionRepositoryJson Repo = new();

    public static void SaveGame(GameSession session)
    {
        Console.Write("\nEnter a name for the save: ");
        var name = Console.ReadLine()?.Trim();

        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("❌ Save canceled — invalid name.");
            Console.ReadKey();
            return;
        }

        session.Name = name;
        Repo.Save(session);
        Console.WriteLine("✅ Game saved successfully!");
        Console.ReadKey();
    }
    
    public static void UpdateGame(GameSession session)
    {
        if (string.IsNullOrWhiteSpace(session.SourceFileName))
        {
            Console.WriteLine("No loaded save to update. Use Save (S) first.");
            Console.ReadKey();
            return;
        }

        try
        {
            Repo.Update(session, session.SourceFileName);
            Console.WriteLine($"Game updated: {session.SourceFileName}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to update: {ex.Message}");
        }

        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }


    public static void ListSaves()
    {
        var saves = Repo.List();
        Console.Clear();
        Console.WriteLine("=== Saved Games ===\n");
        if (saves.Count == 0)
        {
            Console.WriteLine("No saves found.");
        }
        else
        {
            foreach (var s in saves)
                Console.WriteLine($"• {s}");
        }
        Console.ReadKey();
    }

    public static GameSession? LoadGame()
    {
        var saves = Repo.List();
        if (saves.Count == 0)
        {
            Console.WriteLine("No saved games available.");
            Console.ReadKey();
            return null;
        }

        int selected = 0;
        ConsoleKey key;
        do
        {
            Console.Clear();
            Console.WriteLine("=== Select a Saved Game ===\n");
            for (int i = 0; i < saves.Count; i++)
            {
                if (i == selected)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"> {saves[i]}");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine($"  {saves[i]}");
                }
            }

            key = Console.ReadKey(true).Key;
            if (key == ConsoleKey.UpArrow) selected = (selected == 0) ? saves.Count - 1 : selected - 1;
            if (key == ConsoleKey.DownArrow) selected = (selected == saves.Count - 1) ? 0 : selected + 1;

        } while (key != ConsoleKey.Enter);

        // Load the session
        var session = Repo.Load(saves[selected]);

        // ✅ Track the source file so we can update it later
        session.SourceFileName = saves[selected];

        return session;
    }

    public static void DeleteSave()
    {
        var saves = Repo.List();
        if (saves.Count == 0)
        {
            Console.WriteLine("No saves to delete.");
            Console.ReadKey();
            return;
        }

        int selected = 0;
        ConsoleKey key;
        do
        {
            Console.Clear();
            Console.WriteLine("=== Delete a Saved Game ===\n");
            for (int i = 0; i < saves.Count; i++)
            {
                if (i == selected)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"> {saves[i]}");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine($"  {saves[i]}");
                }
            }

            key = Console.ReadKey(true).Key;
            if (key == ConsoleKey.UpArrow) selected = (selected == 0) ? saves.Count - 1 : selected - 1;
            if (key == ConsoleKey.DownArrow) selected = (selected == saves.Count - 1) ? 0 : selected + 1;

        } while (key != ConsoleKey.Enter);

        Repo.Delete(saves[selected]);
        Console.WriteLine("Deleted.");
        Console.ReadKey();
    }
}