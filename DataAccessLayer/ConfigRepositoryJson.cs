namespace DataAccessLayer;
using BLL;
using System.Text.Json;

public class ConfigRepositoryJson : IRepository<GameConfiguration>
{
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true,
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

    public string Save(GameConfiguration config)
    {
        var dir = FilesystemHelpers.GetConfigDirectory();
        Directory.CreateDirectory(dir);

        string fileName;

        //If already loaded from file, update it instead of creating new
        if (!string.IsNullOrEmpty(config.SourceFileName))
        {
            // If the name has changed, treat it as a new save
            var currentNameSafe = string.Concat(config.Name.Split(Path.GetInvalidFileNameChars()));
            var oldNamePart = Path.GetFileNameWithoutExtension(config.SourceFileName)
                ?.Split(" - ")?[0] ?? "";

            if (!string.Equals(currentNameSafe, oldNamePart, StringComparison.OrdinalIgnoreCase))
            {
                // Name changed → generate new filename
                fileName = $"{currentNameSafe} - {config.BoardWidth}x{config.BoardHeight} - win{config.WinCondition}.json";
            }
            else
            {
                // Same name → update existing file
                fileName = config.SourceFileName.EndsWith(".json")
                    ? config.SourceFileName
                    : config.SourceFileName + ".json";
            }
        }
        else
        {
            //New configuration — sanitize name and generate filename
            var safeName = string.Concat(config.Name.Split(Path.GetInvalidFileNameChars()));
            if (string.IsNullOrWhiteSpace(safeName))
                throw new ArgumentException("Configuration name cannot be empty or contain only invalid characters.");

            fileName = $"{safeName} - {config.BoardWidth}x{config.BoardHeight} - win{config.WinCondition}.json";
        }

        var fullPath = Path.Combine(dir, fileName);

        //Safe write with temp file
        var jsonStr = JsonSerializer.Serialize(config, _jsonOptions);
        var tempPath = fullPath + ".tmp";

        File.WriteAllText(tempPath, jsonStr);
        File.Move(tempPath, fullPath, overwrite: true);
        
        //Update SourceFileName so future saves know this is the same file
        config.SourceFileName = fileName;

        return Path.GetFileNameWithoutExtension(fileName);
    }

    public GameConfiguration Load(string id)
    {
        var fullPath = Path.Combine(FilesystemHelpers.GetConfigDirectory(), id + ".json");
        if (!File.Exists(fullPath))
            throw new FileNotFoundException("Configuration not found.", fullPath);

        var jsonText = File.ReadAllText(fullPath);
        var config = JsonSerializer.Deserialize<GameConfiguration>(jsonText, _jsonOptions);

        if (config == null)
            throw new InvalidDataException($"Failed to deserialize configuration file: {id}");

        //Track the source file for update support
        config.SourceFileName = Path.GetFileName(fullPath);

        return config;
    }

    public void Delete(string id)
    {
        var fullPath = Path.Combine(FilesystemHelpers.GetConfigDirectory(), id + ".json");
        if (File.Exists(fullPath))
            File.Delete(fullPath);
    }
}
