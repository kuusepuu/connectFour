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

    public List<(string id, string description)> List()
    {
        var dir = FilesystemHelpers.GetConfigDirectory();

        return Directory
            .EnumerateFiles(dir, "*.json")
            .Select(f =>
            {

                var nameWithoutExt = Path.GetFileNameWithoutExtension(f);
                return (id: nameWithoutExt, description: nameWithoutExt);
            })
            .ToList();
    }
    
    public async Task<List<(string id, string description)>> ListAsync()
    {
        return List();
    }

    //TODO: reduce code duplication in save and save new (refactor)
    public string Save(GameConfiguration config)
    {
        config.RecomputeHash();
        // Check for duplicate configuration by hash
        var existingConfigs = List();
        foreach (var existingConfig in existingConfigs)
        {
            try
            {
                var existingConf = Load(existingConfig.id);
                if (existingConf.HashId == config.HashId)
                {
                    config.CopyFrom(existingConf);
                    return existingConfig.id;
                }
            }
            catch
            {
                continue;
            }
        }
        
        var dir = FilesystemHelpers.GetConfigDirectory();
        Directory.CreateDirectory(dir);

        string fileName;

        //If already loaded from file, update it instead of creating new
        if (!string.IsNullOrEmpty(config.SourceFileName))
        {
            // Same name → update existing file
            fileName = config.SourceFileName.EndsWith(".json")
                ? config.SourceFileName
                : config.SourceFileName + ".json";
        }
        else
        {
            //New configuration — sanitize name and generate filename
            var safeName = string.Concat(config.ShortId.Split(Path.GetInvalidFileNameChars()));
            if (string.IsNullOrWhiteSpace(safeName))
                throw new ArgumentException("Configuration name cannot be empty or contain only invalid characters.");

            fileName = $"{safeName} - {config.BoardWidth}x{config.BoardHeight} - win{config.WinCondition} - {DateTime.Now:yyyyMMdd_HHmmss}.json";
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

    public string SaveNew(GameConfiguration config)
    {
        config.RecomputeHash();
        // Check for duplicate configuration by hash
        var existingConfigs = List();
        foreach (var existingConfig in existingConfigs)
        {
            try
            {
                var existingConf = Load(existingConfig.id);
                if (existingConf.HashId == config.HashId)
                {
                    config.CopyFrom(existingConf);
                    return existingConfig.id;
                }
            }
            catch
            {
                continue;
            }
        }
        
        var dir = FilesystemHelpers.GetConfigDirectory();
        Directory.CreateDirectory(dir);

        // Sanitize name
        var safeName = string.Concat(config.ShortId.Split(Path.GetInvalidFileNameChars()));
        if (string.IsNullOrWhiteSpace(safeName))
            throw new ArgumentException("Configuration name cannot be empty or contain only invalid characters.");

        // Generate new filename with timestamp to avoid collision
        var fileName =
            $"{safeName} - {config.BoardWidth}x{config.BoardHeight} - win{config.WinCondition} - {DateTime.Now:yyyyMMdd_HHmmss}.json";

        var fullPath = Path.Combine(dir, fileName);

        // Serialize
        var jsonStr = JsonSerializer.Serialize(config, _jsonOptions);
        var tempPath = fullPath + ".tmp";
        File.WriteAllText(tempPath, jsonStr);
        File.Move(tempPath, fullPath, overwrite: true);

        // Update SourceFileName so future Save calls know this is a file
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
        
        //TODO: temporary, remove after all old json files have been deleted
        // Ensure hash is computed for loaded configs
        if (string.IsNullOrEmpty(config.HashId))
        {
            config.RecomputeHash();
        }

        return config;
    }

    public void Delete(string id)
    {
        var fullPath = Path.Combine(FilesystemHelpers.GetConfigDirectory(), id + ".json");
        if (File.Exists(fullPath))
            File.Delete(fullPath);
    }
}