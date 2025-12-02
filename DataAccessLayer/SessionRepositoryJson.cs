using Microsoft.EntityFrameworkCore.ValueGeneration.Internal;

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

    private string GetDirectory() => FilesystemHelpers.GetGameDirectory();
    
    public List<(string id, string description)> List()
    {
        var dir = GetDirectory();

        return Directory
            .EnumerateFiles(dir, "*.json")
            .Select(f =>
            {
                var nameWithoutExt = Path.GetFileNameWithoutExtension(f);
                return (id: nameWithoutExt, description: nameWithoutExt);
            })
            .ToList();
    }
    
    public Task<List<(string id, string description)>> ListAsync()
    {
        return Task.FromResult(List());
    }

    public string Save(GameSession session)
    {
        var dir = GetDirectory();
        if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);

        // Determine if this is an update or a new save
        string fileName;

        if (!string.IsNullOrEmpty(session.SourceFileName))
        {
            // Update existing file
            fileName = session.SourceFileName.EndsWith(".json")
                ? session.SourceFileName
                : session.SourceFileName + ".json";
        }
        else
        {
            // New save — clean filename and add unique suffix
            var safeName = string.Concat(session.Name.Split(Path.GetInvalidFileNameChars()));
            if (string.IsNullOrWhiteSpace(safeName))
                throw new ArgumentException("Game name cannot be empty or invalid.");

            //TODO: add more info to name like in config
            fileName = $"{safeName}_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.json";
            session.SourceFileName = Path.GetFileNameWithoutExtension(fileName);
        }

        var fullPath = Path.Combine(dir, fileName);
        var tempPath = fullPath + ".tmp";
        session.ToFlatBoardJson();

        var json = JsonSerializer.Serialize(session, _jsonOptions);
        File.WriteAllText(tempPath, json);
        File.Move(tempPath, fullPath, overwrite: true);

        return Path.GetFileNameWithoutExtension(fileName);
    }
    
    public string SaveNew(GameSession session)
    {
        var dir = GetDirectory();
        if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);

        // Sanitize the name
        var safeName = string.Concat(session.Name.Split(Path.GetInvalidFileNameChars()));
        if (string.IsNullOrWhiteSpace(safeName))
            throw new ArgumentException("Game name cannot be empty or invalid.");

        // Always create a new filename with timestamp
        var fileName = $"{safeName}_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.json";

        var fullPath = Path.Combine(dir, fileName);
        var tempPath = fullPath + ".tmp";
        session.ToFlatBoardJson();

        var json = JsonSerializer.Serialize(session, _jsonOptions);
        File.WriteAllText(tempPath, json);
        File.Move(tempPath, fullPath, overwrite: true);

        return Path.GetFileNameWithoutExtension(fileName);
    }

    public GameSession Load(string id)
    {
        var dir = GetDirectory();
        var fullPath = Path.Combine(dir, id + ".json");

        if (!File.Exists(fullPath))
            throw new FileNotFoundException($"Save '{id}' not found.", fullPath);

        var jsonText = File.ReadAllText(fullPath);
        var session = JsonSerializer.Deserialize<GameSession>(jsonText, _jsonOptions)
                      ?? throw new InvalidDataException($"Failed to deserialize '{id}'.");
        session.RestoreBoardFromFlat(session.SerializedBoard, 
            session.Config.BoardWidth, 
            session.Config.BoardHeight);

        // Track where it came from 
        session.SourceFileName = id;
        return session;
    }

    public async Task<GameSession> LoadAsync(string id)
    {
        var dir = GetDirectory();
        var fullPath = Path.Combine(dir, id + ".json");

        if (!File.Exists(fullPath))
            throw new FileNotFoundException($"Save '{id}' not found.", fullPath);

        var jsonText = await File.ReadAllTextAsync(fullPath).ConfigureAwait(false);

        var session = JsonSerializer.Deserialize<GameSession>(jsonText, _jsonOptions)
                      ?? throw new InvalidDataException($"Failed to deserialize '{id}'.");

        // Restore state
        session.RestoreBoardFromFlat(session.SerializedBoard,
            session.Config.BoardWidth,
            session.Config.BoardHeight);

        // Track where it came from
        session.SourceFileName = id;

        return session;
    }


    public void Delete(string id)
    {
        var dir = GetDirectory();
        var fullPath = Path.Combine(dir, id + ".json");
        if (File.Exists(fullPath))
            File.Delete(fullPath);
    }

    public Task DeleteAsync(string id)
    {
        Delete(id);
        return Task.CompletedTask;
    }
}
