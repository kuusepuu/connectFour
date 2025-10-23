namespace DataAccessLayer;
using BLL;
using System.Text.Json;

public class SessionRepositoryJson : IRepository<GameSession>
{
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    public List<string> List()
    {
        var dir = FilesystemHelpers.GetGameDirectory();
        return Directory
            .EnumerateFiles(dir, "*.json")
            .Select(f => Path.GetFileNameWithoutExtension(f))
            .ToList();
    }

    public string Save(GameSession session)
    {
        var dir = FilesystemHelpers.GetGameDirectory();

        // Clean invalid filename characters
        var safeName = string.Concat(session.Name.Split(Path.GetInvalidFileNameChars()));
        if (string.IsNullOrWhiteSpace(safeName))
            throw new ArgumentException("Game name cannot be empty or contain only invalid characters.");

        // Add timestamp to avoid accidental overwrite by default
        var fileName = $"{safeName}_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.json";
        var fullPath = Path.Combine(dir, fileName);

        // If a file already exists with the same name (rare if timestamp used)
        if (File.Exists(fullPath))
        {
            Console.WriteLine($"A save named '{session.Name}' already exists!");
            Console.Write("Would you like to overwrite it? (y/n): ");
            var key = Console.ReadKey(true).Key;
            Console.WriteLine();

            if (key != ConsoleKey.Y)
            {
                Console.Write("Enter a new save name: ");
                var newName = Console.ReadLine()?.Trim();

                if (string.IsNullOrEmpty(newName))
                    throw new InvalidOperationException("No name provided; canceling save.");

                session.Name = newName;
                
                return Save(session);
            }
        }

        // Save JSON safely
        var jsonStr = JsonSerializer.Serialize(session, _jsonOptions);
        var tempPath = fullPath + ".tmp";

        File.WriteAllText(tempPath, jsonStr);
        File.Move(tempPath, fullPath, overwrite: true);

        Console.WriteLine($"Game saved as: {fileName}");
        return Path.GetFileNameWithoutExtension(fileName);
    }
    
    public void Update(GameSession session, string fileName)
    {
        var fullPath = Path.Combine(FilesystemHelpers.GetGameDirectory(), fileName + ".json");

        // Write safely to temp file first
        var tempPath = fullPath + ".tmp";
        var jsonStr = JsonSerializer.Serialize(session, _jsonOptions);
        File.WriteAllText(tempPath, jsonStr);
        File.Move(tempPath, fullPath, overwrite: true);
    }
    
    public GameSession Load(string id)
    {
        var fullPath = Path.Combine(FilesystemHelpers.GetGameDirectory(), id + ".json");
        if (!File.Exists(fullPath))
            throw new FileNotFoundException("Save not found.", fullPath);

        var jsonText = File.ReadAllText(fullPath);
        var session = JsonSerializer.Deserialize<GameSession>(jsonText, _jsonOptions);

        return session ?? throw new InvalidDataException($"Failed to deserialize save file: {id}");
    }

    public void Delete(string id)
    {
        var fullPath = Path.Combine(FilesystemHelpers.GetGameDirectory(), id + ".json");
        if (File.Exists(fullPath))
        {
            Console.Write($"Are you sure you want to delete '{id}'? (y/n): ");
            if (Console.ReadKey(true).Key == ConsoleKey.Y)
            {
                File.Delete(fullPath);
                Console.WriteLine("Deleted successfully.");
            }
            else
            {
                Console.WriteLine("Delete canceled.");
            }
        }
        else
        {
            Console.WriteLine("No such save exists.");
        }
    }
}