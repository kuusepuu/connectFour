using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer;
using BLL;

//TODO: reduce code duplication
public class ConfigRepositoryEF: IRepository<GameConfiguration>
{
    private readonly AppDbContext _dbContext;
    public ConfigRepositoryEF(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public List<(string id, string description)> List()
    {
        var res = new List<(string id, string description)>();
        foreach (var dbConf in _dbContext.GameConfigurations)
        {
            res.Add(
                (
                    dbConf.Id.ToString(),
                    dbConf.ToString()
                )
            );
        }

        return res;
    }
    
    public async Task<List<(string id, string description)>> ListAsync()
    {
        return (await _dbContext.GameConfigurations.ToListAsync())
            .Select(dbConf => (dbConf.Id.ToString(), dbConf.ToString()))
            .ToList();
    }

    private bool HandleDuplicateHashCheck(GameConfiguration data, bool isNewEntity)
    {
        data.RecomputeHash();
        var existingByHash = _dbContext.GameConfigurations.AsNoTracking().FirstOrDefault(c => c.HashId == data.HashId);
        if (existingByHash != null)
        {
            // For SaveNew, always copy from existing
            // For Save, only copy if it's a different entity
            if (isNewEntity || existingByHash.Id != data.Id)
            {
                _dbContext.Entry(data).State = EntityState.Detached;
                data.CopyFrom(existingByHash);
                return true; // Duplicate found and handled
            }
        }
        return false; // No duplicate or not applicable
    }

    private async Task<bool> HandleDuplicateHashCheckAsync(GameConfiguration data, bool isNewEntity)
    {
        data.RecomputeHash();
        var existingByHash = await _dbContext.GameConfigurations
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.HashId == data.HashId);
        if (existingByHash != null)
        {
            if (isNewEntity || existingByHash.Id != data.Id)
            {
                _dbContext.Entry(data).State = EntityState.Detached;
                data.CopyFrom(existingByHash);
                return true;
            }
        }
        return false;
    }

    public string Save(GameConfiguration data)
    {
        if (HandleDuplicateHashCheck(data, false))
        {
            return data.Id.ToString();
        }
        
        var existing = _dbContext.GameConfigurations.FirstOrDefault(c => c.Id == data.Id);
        if (existing != null)
        {
            // Copy properties except Id and HashId
            existing.BoardWidth = data.BoardWidth;
            existing.BoardHeight = data.BoardHeight;
            existing.WinCondition = data.WinCondition;
            existing.IsCylindrical = data.IsCylindrical;
            existing.Player1Color = data.Player1Color;
            existing.Player2Color = data.Player2Color;
            existing.P1Type = data.P1Type;
            existing.P2Type = data.P2Type;
            // Update hash if any properties changed
            existing.RecomputeHash();
        }
        else
        {
            // New entity - ensure hash is computed
            if (string.IsNullOrEmpty(data.HashId))
            {
                data.RecomputeHash();
            }
            _dbContext.GameConfigurations.Add(data);
        }

        _dbContext.SaveChanges();
        return data.Id.ToString();
    }

    public async Task<string> SaveAsync(GameConfiguration data)
    {
        if (await HandleDuplicateHashCheckAsync(data, false))
        {
            return data.Id.ToString();
        }
        
        var existing = await _dbContext.GameConfigurations.FirstOrDefaultAsync(c => c.Id == data.Id);
        if (existing != null)
        {
            existing.BoardWidth = data.BoardWidth;
            existing.BoardHeight = data.BoardHeight;
            existing.WinCondition = data.WinCondition;
            existing.IsCylindrical = data.IsCylindrical;
            existing.Player1Color = data.Player1Color;
            existing.Player2Color = data.Player2Color;
            existing.P1Type = data.P1Type;
            existing.P2Type = data.P2Type;
            existing.RecomputeHash();
        }
        else
        {
            if (string.IsNullOrEmpty(data.HashId))
            {
                data.RecomputeHash();
            }
            _dbContext.GameConfigurations.Add(data);
        }

        await _dbContext.SaveChangesAsync();
        return data.Id.ToString();
    }

    public string SaveNew(GameConfiguration data, string? name = null)
    {
        if (HandleDuplicateHashCheck(data, true))
        {
            return data.Id.ToString();
        }
        
        var newConfig = new GameConfiguration()
        {
            BoardWidth = data.BoardWidth,
            BoardHeight = data.BoardHeight,
            WinCondition = data.WinCondition,
            IsCylindrical = data.IsCylindrical,
            Player1Color = data.Player1Color,
            Player2Color = data.Player2Color,
            P1Type = data.P1Type,
            P2Type = data.P2Type
        };

        // Ensure hash is computed for new config
        newConfig.RecomputeHash();
        _dbContext.GameConfigurations.Add(newConfig);
        _dbContext.SaveChanges();

        return newConfig.Id.ToString();
    }
    
    //name parameter only to satisfy interface
    public async Task<string> SaveNewAsync(GameConfiguration data, string? name = null)
    {
        // Check for duplicates first
        if (await HandleDuplicateHashCheckAsync(data, true))
        {
            return data.Id.ToString();
        }

        var newConfig = new GameConfiguration()
        {
            BoardWidth = data.BoardWidth,
            BoardHeight = data.BoardHeight,
            WinCondition = data.WinCondition,
            IsCylindrical = data.IsCylindrical,
            Player1Color = data.Player1Color,
            Player2Color = data.Player2Color,
            P1Type = data.P1Type,
            P2Type = data.P2Type
        };

        // Compute hash for the new configuration
        newConfig.RecomputeHash();

        // Add and save asynchronously
        _dbContext.GameConfigurations.Add(newConfig);
        await _dbContext.SaveChangesAsync();

        return newConfig.Id.ToString();
    }
    
    public GameConfiguration Load(string id)
    {
        var guid = Guid.Parse(id);
        var config = _dbContext.GameConfigurations.AsNoTracking().FirstOrDefault(c => c.Id == guid);

        if (config == null)
            throw new KeyNotFoundException($"GameConfiguration with Id {id} not found.");

        return config;
    }

    public async Task<GameConfiguration> LoadAsync(string id)
    {
        var guid = Guid.Parse(id);
        var config = await _dbContext.GameConfigurations
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == guid);

        if (config == null)
            throw new KeyNotFoundException($"GameConfiguration with Id {id} not found.");

        return config;
    }
    public void Delete(string id)
    {
        var guid = Guid.Parse(id);
        var config = _dbContext.GameConfigurations.Find(guid);
        if (config == null) return;
        _dbContext.GameConfigurations.Remove(config);
        _dbContext.SaveChanges();
    }

    //maybe switch out for Tryparse, ill leave parse for now
    public async Task DeleteAsync(string id)
    {
        var guid = Guid.Parse(id);
        var config = await _dbContext.GameConfigurations.FindAsync(guid);
        if (config == null) return;
        _dbContext.GameConfigurations.Remove(config);
        await _dbContext.SaveChangesAsync();
    }

}