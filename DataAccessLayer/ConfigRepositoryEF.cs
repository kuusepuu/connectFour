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
        // Assign a new Guid so EF treats it as a new entity
        data.Id = Guid.NewGuid();

        _dbContext.GameConfigurations.Add(data);
        _dbContext.SaveChanges();

        return data.Id.ToString();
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