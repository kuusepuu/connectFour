using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer;
using BLL;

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
                    //TODO: add more info to name either here or in save
                    dbConf.Id.ToString(),
                    dbConf.Name
                )
            );
        }

        return res;
    }
    
    public async Task<List<(string id, string description)>> ListAsync()
    {
        var res = new List<(string id, string description)>();
        foreach (var dbConf in await _dbContext.GameConfigurations.ToListAsync())
        {
            res.Add(
                (
                    //TODO: add more info to name either here or in save
                    dbConf.Id.ToString(),
                    dbConf.Name
                )
            );
        }

        return res;
    }

    public string Save(GameConfiguration data)
    {
        var existing = _dbContext.GameConfigurations.FirstOrDefault(c => c.Id == data.Id);
        if (existing != null)
        {
            // Copy properties except Id
            existing.Name = data.Name;
            existing.BoardWidth = data.BoardWidth;
            existing.BoardHeight = data.BoardHeight;
            existing.WinCondition = data.WinCondition;
            existing.IsCylindrical = data.IsCylindrical;
            existing.Player1Color = data.Player1Color;
            existing.Player2Color = data.Player2Color;
            existing.P1Type = data.P1Type;
            existing.P2Type = data.P2Type;
        }
        else
        {
            // New entity
            _dbContext.GameConfigurations.Add(data);
        }

        _dbContext.SaveChanges();
        return data.Id.ToString();
    }
    
    public string SaveNew(GameConfiguration data)
    {
        var newConfig = new GameConfiguration()
        {
            Name = data.Name,
            BoardWidth = data.BoardWidth,
            BoardHeight = data.BoardHeight,
            WinCondition = data.WinCondition,
            IsCylindrical = data.IsCylindrical,
            Player1Color = data.Player1Color,
            Player2Color = data.Player2Color,
            P1Type = data.P1Type,
            P2Type = data.P2Type
        };

        _dbContext.GameConfigurations.Add(newConfig);
        _dbContext.SaveChanges();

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

    public void Delete(string id)
    {
        var guid = Guid.Parse(id);
        var config = _dbContext.GameConfigurations.Find(guid);
        if (config != null)
        {
            _dbContext.GameConfigurations.Remove(config);
            _dbContext.SaveChanges();
        }
    }

}