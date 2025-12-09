using Microsoft.EntityFrameworkCore.ValueGeneration.Internal;

namespace DataAccessLayer;

using BLL;
using System.Text.Json;

//TODO: should i have filenames without json or with json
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
        return SaveInternal(session, forceNew: false);
    }

    public string SaveNew(GameSession session, string? name = null)
    {
        return SaveInternal(session, forceNew: true, name);
    }

    public Task<string> SaveAsync(GameSession session)
    {
        return SaveInternalAsync(session, forceNew: false);
    }

    public Task<string> SaveNewAsync(GameSession session, string? name = null)
    {
        return SaveInternalAsync(session, forceNew: true, name);
    }


    private string SaveInternal(GameSession session, bool forceNew, string? name = null)
    {
        var dir = GetDirectory();
        Directory.CreateDirectory(dir);

        string fileName = GetFileName(session, forceNew, name);
        var fullPath = Path.Combine(dir, fileName);
        var tempPath = fullPath + ".tmp";

        session.ToFlatBoardJson();
        var json = JsonSerializer.Serialize(session, _jsonOptions);

        File.WriteAllText(tempPath, json);
        File.Move(tempPath, fullPath, overwrite: true);

        return Path.GetFileNameWithoutExtension(fileName);
    }


    private async Task<string> SaveInternalAsync(GameSession session, bool forceNew, string? name = null)
    {
        var dir = GetDirectory();
        Directory.CreateDirectory(dir); // sync only

        string fileName = GetFileName(session, forceNew, name);
        var fullPath = Path.Combine(dir, fileName);
        var tempPath = fullPath + ".tmp";

        session.ToFlatBoardJson();
        var json = JsonSerializer.Serialize(session, _jsonOptions);

        await File.WriteAllTextAsync(tempPath, json); // real async
        File.Move(tempPath, fullPath, overwrite: true); // sync only

        return Path.GetFileNameWithoutExtension(fileName);
    }


    private string GetFileName(GameSession session, bool forceNew, string? name = null)
    {
        if (!forceNew && !string.IsNullOrEmpty(session.SourceFileName))
        {
            // Update existing file
            return session.SourceFileName.EndsWith(".json")
                ? session.SourceFileName
                : session.SourceFileName + ".json";
        }
        
        session.Name = name != null ? name + " " + session.Name : session.Name;

        // New filename
        var safeName = string.Concat(session.Name.Split(Path.GetInvalidFileNameChars()));
        if (string.IsNullOrWhiteSpace(safeName))
            throw new ArgumentException("Game name cannot be empty or invalid.");

        // TODO: thimk of better filename
        var fileName = $"{safeName}_{DateTime.Now:yyyy-MM-dd_HH-mm-ss-fff}.json";

        if (!forceNew)
        {
            session.SourceFileName = Path.GetFileNameWithoutExtension(fileName);
        }

        return fileName;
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