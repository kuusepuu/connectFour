namespace DataAccessLayer;
using BLL;
using System.Text.Json;

public class ConfigRepositoryJson : IRepository<GameConfiguration>
{
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true, // Human-readable
        PropertyNameCaseInsensitive = true
    };

    public List<string> List()
    {
        var dir = FilesystemHelpers.GetConfigDirectory();
        return Directory
            .EnumerateFiles(dir, "*.json")
            .Select(f => Path.GetFileNameWithoutExtension(f))
            .ToList();
    }

    public string Save(GameConfiguration data)
    {
        var dir = FilesystemHelpers.GetConfigDirectory();

        // Clean up unsafe filename characters
        var safeName = string.Concat(data.Name.Split(Path.GetInvalidFileNameChars()));
        if (string.IsNullOrWhiteSpace(safeName))
            throw new ArgumentException("Configuration name cannot be empty or contain only invalid characters.");

        var fileName = $"{safeName} - {data.BoardWidth}x{data.BoardHeight} - win{data.WinCondition}.json";
        var fullPath = Path.Combine(dir, fileName);

        // Check if file already exists
        if (File.Exists(fullPath))
        {
            Console.WriteLine($"A configuration named '{data.Name}' already exists!");
            Console.Write("Would you like to overwrite it? (y/n): ");
            var key = Console.ReadKey(true).Key;
            Console.WriteLine();

            if (key != ConsoleKey.Y)
            {
                // Ask for a new name instead
                Console.Write("Enter a new configuration name: ");
                var newName = Console.ReadLine()?.Trim();

                if (string.IsNullOrEmpty(newName))
                    throw new InvalidOperationException("No name provided; canceling save.");

                // Update name and try again recursively
                data.Name = newName;
                return Save(data);
            }
        }

        // Write JSON safely (to temp file first)
        var jsonStr = JsonSerializer.Serialize(data, _jsonOptions);
        var tempPath = fullPath + ".tmp";

        File.WriteAllText(tempPath, jsonStr);
        File.Move(tempPath, fullPath, overwrite: true);

        Console.WriteLine($"Configuration saved as: {fileName}");
        return Path.GetFileNameWithoutExtension(fileName);
    }

    public GameConfiguration Load(string id)
    {
        var fullPath = Path.Combine(FilesystemHelpers.GetConfigDirectory(), id + ".json");
        if (!File.Exists(fullPath))
            throw new FileNotFoundException("Configuration not found.", fullPath);

        var jsonText = File.ReadAllText(fullPath);
        var config = JsonSerializer.Deserialize<GameConfiguration>(jsonText, _jsonOptions);

        return config ?? throw new InvalidDataException($"Failed to deserialize configuration file: {id}");
    }

    public void Delete(string id)
    {
        var fullPath = Path.Combine(FilesystemHelpers.GetConfigDirectory(), id + ".json");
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
            Console.WriteLine("No such file exists.");
        }
    }
}

