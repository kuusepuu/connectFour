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
        var existing = _dbContext.GameSessions
            .Include(gs => gs.ConfInSession)
            .ThenInclude(cis => cis.InPlayConf)
            .FirstOrDefault(gs => gs.Id == data.Id);

        // Compute snapshot hash and deduplicate InPlayConf
        var inPlayConfId = InPlayConf.ComputeHash(data.Config);
        var inPlayConf = _dbContext.InPlayConfs.Find(inPlayConfId) 
                         ?? InPlayConf.FromConfig(data.Config);

        if (existing != null)
        {
            // Update session fields
            existing.Name = data.Name;
            existing.Board = data.Board;
            existing.CurrentPlayer = data.CurrentPlayer;
            existing.IsFinished = data.IsFinished;
            existing.MoveCount = data.MoveCount;
            existing.Winner = data.Winner;

            // Handle ConfInSession
            var cis = existing.ConfInSession.FirstOrDefault();
            if (cis == null)
            {
                cis = new ConfInSession
                {
                    GameSession = existing,
                    InPlayConf = inPlayConf
                };
                _dbContext.ConfInSession.Add(cis);
            }
            else if (cis.InPlayConf.Id != inPlayConf.Id)
            {
                // Replace with new snapshot
                var oldConf = cis.InPlayConf;
                cis.InPlayConf = inPlayConf;
                
            }
        }
        else
        {
            // New session
            var newSession = new GameSession
            {
                Name = data.Name,
                Board = data.Board,
                CurrentPlayer = data.CurrentPlayer,
                IsFinished = data.IsFinished,
                MoveCount = data.MoveCount,
                Winner = data.Winner,
            };

            var cis = new ConfInSession
            {
                GameSession = newSession,
                InPlayConf = inPlayConf
            };

            _dbContext.GameSessions.Add(newSession);
            _dbContext.ConfInSession.Add(cis);
        }

        _dbContext.SaveChanges();

        // Batch cleanup orphan InPlayConf after SaveChanges to minimize DB writes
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
            .Include(gs => gs.ConfInSession)
            .ThenInclude(cis => cis.InPlayConf)
            .FirstOrDefault(gs => gs.Id == guid);

        if (session == null)
            throw new KeyNotFoundException($"GameSession {id} not found.");

        // Restore Config from first linked InPlayConf
        var cisEntry = session.ConfInSession.FirstOrDefault();
        if (cisEntry != null)
        {
            var ipc = cisEntry.InPlayConf;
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
        }

        return session;
    }

    public void Delete(string id)
    {
        var guid = Guid.Parse(id);
        var session = _dbContext.GameSessions
            .Include(gs => gs.ConfInSession)
            .ThenInclude(cis => cis.InPlayConf)
            .FirstOrDefault(gs => gs.Id == guid);

        if (session == null) return;

        // Delete session (cascade deletes ConfInSession)
        _dbContext.GameSessions.Remove(session);
        _dbContext.SaveChanges();

        // Batch cleanup orphan InPlayConf
        CleanupOrphanInPlayConfs();
    }
    
    /// <summary>
    /// Remove InPlayConf if it has no linked ConfInSession entries.
    /// </summary>
    private void CleanupOrphanInPlayConfs()
    {
        var orphanConfs = _dbContext.InPlayConfs
            .Where(ipc => !_dbContext.ConfInSession.Any(cis => cis.InPlayConfId == ipc.Id))
            .ToList();

        if (orphanConfs.Count > 0)
        {
            _dbContext.InPlayConfs.RemoveRange(orphanConfs);
            _dbContext.SaveChanges();
        }
    }
}