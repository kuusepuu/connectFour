using BLL;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer;

public class SessionRepositoryEF: IRepository<GameSession>
{
    private readonly AppDbContext _dbContext;
    
    public SessionRepositoryEF(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public List<(string id, string description)> List()
    {
        var result = new List<(string id, string description)>();
        foreach (var dbSession in _dbContext.GameSessions)
        {
            result.Add(
                (
                    dbSession.Id.ToString(),
                    dbSession.Name
                )
            );
        }
        
        return result;
    }

     public string Save(GameSession data)
    {
        // Compute snapshot ID from config (deduplicate InPlayConf)
        var inPlayConfId = InPlayConf.ComputeHash(data.Config);
        var inPlayConf = _dbContext.InPlayConfs
            .Find(inPlayConfId) ?? InPlayConf.FromConfig(data.Config);

        if (_dbContext.InPlayConfs.Find(inPlayConfId) == null)
            _dbContext.InPlayConfs.Add(inPlayConf);

        // Try to find existing GameSession
        var existing = _dbContext.GameSessions
            .Include(gs => gs.InPlayConf)
            .FirstOrDefault(gs => gs.Id == data.Id);

        if (existing != null)
        {
            // Update fields
            existing.Name = data.Name;
            existing.SerializedBoard = data.SerializedBoard;
            existing.CurrentPlayer = data.CurrentPlayer;
            existing.IsFinished = data.IsFinished;
            existing.MoveCount = data.MoveCount;
            existing.Winner = data.Winner;

            // Update InPlayConf link
            existing.InPlayConf = inPlayConf;
        }
        else
        {
            // Create new GameSession
            var newSession = new GameSession
            {
                Id = data.Id == Guid.Empty ? Guid.NewGuid() : data.Id,
                Name = data.Name,
                SerializedBoard = data.SerializedBoard,
                CurrentPlayer = data.CurrentPlayer,
                IsFinished = data.IsFinished,
                MoveCount = data.MoveCount,
                Winner = data.Winner,
                InPlayConf = inPlayConf
            };

            _dbContext.GameSessions.Add(newSession);
        }

        _dbContext.SaveChanges();

        // Cleanup any orphaned InPlayConf
        CleanupOrphanInPlayConfs();

        return data.Id.ToString();
    }

    public string SaveNew(GameSession data)
    {
        data.Id = Guid.NewGuid();
        return Save(data);
    }

    public GameSession Load(string id)
    {
        var guid = Guid.Parse(id);

        var session = _dbContext.GameSessions
            .Include(gs => gs.InPlayConf)
            .FirstOrDefault(gs => gs.Id == guid);

        if (session == null)
            throw new KeyNotFoundException($"GameSession {id} not found.");

        // Rebuild GameConfiguration from InPlayConf
        var ipc = session.InPlayConf!;
        session.Config = new GameConfiguration
        {
            Name = ipc.Name,
            BoardWidth = ipc.BoardWidth,
            BoardHeight = ipc.BoardHeight,
            WinCondition = ipc.WinCondition,
            IsCylindrical = ipc.IsCylindrical,
            Player1Color = ipc.Player1Color,
            Player2Color = ipc.Player2Color,
            P1Type = ipc.P1Type,
            P2Type = ipc.P2Type
        };

        return session;
    }

    public void Delete(string id)
    {
        var guid = Guid.Parse(id);
        var session = _dbContext.GameSessions
            .Include(gs => gs.InPlayConf)
            .FirstOrDefault(gs => gs.Id == guid);

        if (session == null) return;

        _dbContext.GameSessions.Remove(session);
        _dbContext.SaveChanges();

        // Cleanup any InPlayConf now orphaned
        CleanupOrphanInPlayConfs();
    }


    /// Removes any InPlayConf that no longer has any GameSession referencing it.
    private void CleanupOrphanInPlayConfs()
    {
        var orphanConfs = _dbContext.InPlayConfs
            .Where(ipc => !_dbContext.GameSessions.Any(gs => gs.InPlayConfId == ipc.Id))
            .ToList();

        if (orphanConfs.Any())
        {
            _dbContext.InPlayConfs.RemoveRange(orphanConfs);
            _dbContext.SaveChanges();
        }
    }
}