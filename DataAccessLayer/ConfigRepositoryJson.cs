namespace DataAccessLayer;

using BLL;
using System.Text.Json;

// Apparently Task.Run is a way to get around async, but its not reccommended, because 
// its not optimal and other better reasons

//TODO: should i have filenames without json or with json
public class ConfigRepositoryJson : IRepository<GameConfiguration>
{
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    //TODO: make listed names better either through tostring or something better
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
    
    // no reasonable or real way to make it async
    // like db so this is to make it compatible with interface
    public Task<List<(string id, string description)>> ListAsync()
    {
        return Task.FromResult(List());
    }

    public string Save(GameConfiguration config)
    {
        return SaveInternal(config, false);
    }

    public string SaveNew(GameConfiguration config, string? name = null)
    {
        return SaveInternal(config, true);
    }
    
    public Task<string> SaveAsync(GameConfiguration config)
    {
        // Call the real async implementation
        return SaveInternalAsync(config, forceNewFile: false);
    }

    //name parameter only to satisfy interface
    public Task<string> SaveNewAsync(GameConfiguration config, string? name = null)
    {
        return SaveInternalAsync(config, forceNewFile: true);
    }


    private string SaveInternal(GameConfiguration config, bool forceNewFile)
    {
        config.RecomputeHash();
        
        // Check for duplicate configuration by hash
        var existingConfigId = FindExistingConfigByHash(config.HashId);
        if (!string.IsNullOrEmpty(existingConfigId))
        {
            var existingConf = Load(existingConfigId);
            config.CopyFrom(existingConf);
            return existingConfigId;
        }
        
        var dir = FilesystemHelpers.GetConfigDirectory();
        Directory.CreateDirectory(dir);

        string fileName;

        // Determine filename based on whether we're forcing a new file or updating existing
        if (!forceNewFile && !string.IsNullOrEmpty(config.SourceFileName))
        {
            // Update existing file
            fileName = EnsureJsonExtension(config.SourceFileName);
        }
        else
        {
            // Create new file - maintain descriptive format for backward compatibility
            fileName = GenerateDescriptiveFileName(config);
        }

        var fullPath = Path.Combine(dir, fileName);
        var jsonStr = JsonSerializer.Serialize(config, _jsonOptions);
        
        WriteFileSafely(fullPath, jsonStr);
        
        // Update SourceFileName so future saves know this is the same file
        config.SourceFileName = fileName;

        return Path.GetFileNameWithoutExtension(fileName);
    }
    
    private async Task<string> SaveInternalAsync(GameConfiguration config, bool forceNewFile)
    {
        config.RecomputeHash();

        // Hash lookup & file load are sync-only
        var existingConfigId = FindExistingConfigByHash(config.HashId);
        if (!string.IsNullOrEmpty(existingConfigId))
        {
            var existingConf = Load(existingConfigId);
            config.CopyFrom(existingConf);
            return existingConfigId;
        }

        var dir = FilesystemHelpers.GetConfigDirectory();
        Directory.CreateDirectory(dir); // sync only

        string fileName;
        if (!forceNewFile && !string.IsNullOrEmpty(config.SourceFileName))
            fileName = EnsureJsonExtension(config.SourceFileName);
        else
            fileName = GenerateDescriptiveFileName(config);

        var fullPath = Path.Combine(dir, fileName);
        var jsonStr = JsonSerializer.Serialize(config, _jsonOptions);

        await WriteFileSafelyAsync(fullPath, jsonStr);

        config.SourceFileName = fileName;
        return Path.GetFileNameWithoutExtension(fileName);
    }

    private string? FindExistingConfigByHash(string hashId)
    {
        var configs = List();
        foreach (var config in configs)
        {
            //I am not totally sure about this try catch block
            try
            {
                var existingConf = Load(config.id);
                if (existingConf.HashId == hashId)
                {
                    return config.id;
                }
            }
            catch (FileNotFoundException)
            {
                // Config file was deleted between List() and Load() - continue searching
                continue;
            }
            catch (InvalidDataException)
            {
                // Config file is corrupted - continue searching other configs
                continue;
            }
        }
        return null;
    }

    private string EnsureJsonExtension(string fileName)
    {
        return fileName.EndsWith(".json") ? fileName : fileName + ".json";
    }

    private string GenerateDescriptiveFileName(GameConfiguration config)
    {
        var safeShortId = SanitizeFileName(config.ToString());
        if (string.IsNullOrWhiteSpace(safeShortId))
            throw new ArgumentException("Configuration ShortId cannot be empty or contain only invalid characters.");

        // Maintain descriptive format for backward compatibility
        return $"{safeShortId} - {DateTime.Now:yyyyMMdd_HHmmss}.json";
    }

    private string SanitizeFileName(string fileName)
    {
        return string.Concat(fileName.Split(Path.GetInvalidFileNameChars()));
    }

    private void WriteFileSafely(string fullPath, string content)
    {
        var tempPath = fullPath + ".tmp";
        File.WriteAllText(tempPath, content);
        File.Move(tempPath, fullPath, overwrite: true);
    }
    
    private async Task WriteFileSafelyAsync(string fullPath, string content)
    {
        var tempPath = fullPath + ".tmp";
        await File.WriteAllTextAsync(tempPath, content);
        File.Move(tempPath, fullPath, overwrite: true); // no async version exists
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

        // Track the source file for update support
        config.SourceFileName = Path.GetFileName(fullPath);

        return config;
    }

    public async Task<GameConfiguration> LoadAsync(string id)
    {
        var fullPath = Path.Combine(FilesystemHelpers.GetConfigDirectory(), id + ".json");
        if (!File.Exists(fullPath))
            throw new FileNotFoundException("Configuration not found.", fullPath);

        var jsonText = await File.ReadAllTextAsync(fullPath);

        var config = JsonSerializer.Deserialize<GameConfiguration>(jsonText, _jsonOptions);

        if (config == null)
            throw new InvalidDataException($"Failed to deserialize configuration file: {id}");

        config.SourceFileName = Path.GetFileName(fullPath);

        return config;
    }


    public void Delete(string id)
    {
        var fullPath = Path.Combine(FilesystemHelpers.GetConfigDirectory(), id + ".json");
        if (File.Exists(fullPath))
            File.Delete(fullPath);
    }

    public Task DeleteAsync(string id)
    {
        Delete(id);

        return Task.CompletedTask;
    }
}