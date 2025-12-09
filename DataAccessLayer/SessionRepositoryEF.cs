using BLL;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace DataAccessLayer;

//TODO: reduce code duplication
public class SessionRepositoryEF : IRepository<GameSession>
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

    //TODO: make it a helper method that adds async to normal to list if possible?
    public async Task<List<(string id, string description)>> ListAsync()
    {
        return (await _dbContext.GameSessions.ToListAsync())
            .Select(dbsession => (dbsession.Id.ToString(), dbsession.Name))
            .ToList();
    }

    public string Save(GameSession data)
    {
        try
        {
            // --- Create or reuse snapshot ---
            var inPlayConfId = data.Config.HashId;
            var inPlayConf = _dbContext.InPlayConfs.Find(inPlayConfId);
            if (inPlayConf == null)
            {
                inPlayConf = InPlayConf.FromConfig(data.Config);
                _dbContext.InPlayConfs.Add(inPlayConf);
            }

            // --- Serialize the board explicitly ---
            var flat = data.ToFlatBoard();

            // --- Update or insert session ---
            var existing = _dbContext.GameSessions
                .Include(gs => gs.InPlayConf)
                .FirstOrDefault(gs => gs.Id == data.Id);

            if (existing != null)
            {
                existing.Name = data.Name;
                existing.SerializedBoard = flat;
                existing.CurrentPlayer = data.CurrentPlayer;
                existing.IsFinished = data.IsFinished;
                existing.MoveCount = data.MoveCount;
                existing.Winner = data.Winner;
                existing.InPlayConf = inPlayConf;
            }
            else
            {
                var newSession = new GameSession
                {
                    Id = data.Id,
                    Name = data.Name,
                    SerializedBoard = flat,
                    CurrentPlayer = data.CurrentPlayer,
                    IsFinished = data.IsFinished,
                    MoveCount = data.MoveCount,
                    Winner = data.Winner,
                    InPlayConf = inPlayConf
                };
                _dbContext.GameSessions.Add(newSession);
            }

            _dbContext.SaveChanges();
            return data.Id.ToString();
        }
        catch (Exception ex)
        {
            // Log the exception here if needed
            throw new Exception("Failed to save game session: " + ex.Message, ex);
        }
    }

    public string SaveNew(GameSession data, string? name = null)
    {
        var newSession = new GameSession()
        {
            Name = name != null ? name + " " + data.Name : data.Name,
            SerializedBoard = data.SerializedBoard,
            CurrentPlayer = data.CurrentPlayer,
            IsFinished = data.IsFinished,
            MoveCount = data.MoveCount,
            Winner = data.Winner,
            Config = data.Config,
            Board = data.Board
        };

        return Save(newSession);
    }

    //TODO: not totally sure about this, async in a headache
    public async Task<string> SaveAsync(GameSession data)
    {
        try
        {
            // --- Ensure InPlayConf exists or create ---
            var inPlayConfId = data.Config.HashId;
            var inPlayConf = await _dbContext.InPlayConfs.FindAsync(inPlayConfId);


            if (inPlayConf == null)
            {
                inPlayConf = InPlayConf.FromConfig(data.Config);
                _dbContext.InPlayConfs.Add(inPlayConf);
            }


            var flat = data.ToFlatBoard();

            // --- Update or insert GameSession ---
            var existing = await _dbContext.GameSessions
                .Include(gs => gs.InPlayConf)
                .FirstOrDefaultAsync(gs => gs.Id == data.Id);

            if (existing != null)
            {
                existing.Name = data.Name;
                existing.SerializedBoard = flat;
                existing.CurrentPlayer = data.CurrentPlayer;
                existing.IsFinished = data.IsFinished;
                existing.MoveCount = data.MoveCount;
                existing.Winner = data.Winner;
                if (existing.InPlayConfId != inPlayConf.Id)
                {
                    existing.InPlayConf = inPlayConf;
                }
            }
            else
            {
                var newSession = new GameSession
                {
                    Id = data.Id,
                    Name = data.Name,
                    SerializedBoard = flat,
                    CurrentPlayer = data.CurrentPlayer,
                    IsFinished = data.IsFinished,
                    MoveCount = data.MoveCount,
                    Winner = data.Winner,
                    InPlayConf = inPlayConf
                };
                _dbContext.GameSessions.Add(newSession);
            }

            // --- Save everything in one go ---
            await _dbContext.SaveChangesAsync();

            return data.Id.ToString();
        }
        catch (Exception ex)
        {
            // Log the exception here if needed
            throw new Exception("Failed to save game session asynchronously: " + ex.Message, ex);
        }
    }

    
    public async Task<string> SaveNewAsync(GameSession data, string? name = null)
    {
        try
        {
            var newSession = new GameSession()
            {
                Name = name != null ? name + " " + data.Name : data.Name,
                SerializedBoard = data.SerializedBoard,
                CurrentPlayer = data.CurrentPlayer,
                IsFinished = data.IsFinished,
                MoveCount = data.MoveCount,
                Winner = data.Winner,
                Config = data.Config,
                Board = data.Board
            };

            return await SaveAsync(newSession);
        }
        catch (Exception ex)
        {
            // Log the exception here if needed
            throw new Exception("Failed to save new game session asynchronously: " + ex.Message, ex);
        }
    }

    public GameSession Load(string id)
    {
        try
        {
            var guid = Guid.Parse(id);

            var session = _dbContext.GameSessions
                              .Include(gs => gs.InPlayConf)
                              .AsNoTracking()
                              .FirstOrDefault(gs => gs.Id == guid)
                          ?? throw new KeyNotFoundException($"GameSession {id} not found.");

            var ipc = session.InPlayConf!;
            session.Config = new GameConfiguration
            {
                BoardWidth = ipc.BoardWidth,
                BoardHeight = ipc.BoardHeight,
                WinCondition = ipc.WinCondition,
                IsCylindrical = ipc.IsCylindrical,
                Player1Color = ipc.Player1Color,
                Player2Color = ipc.Player2Color,
                P1Type = ipc.P1Type,
                P2Type = ipc.P2Type
            };
            session.Config.RecomputeHash();

            // ---  Explicit reconstruction of the board ---
            session.RestoreBoardFromFlat(session.SerializedBoard, ipc.BoardWidth, ipc.BoardHeight);

            return session;
        }
        catch (Exception ex)
        {
            // Log the exception here if needed
            throw new Exception("Failed to load game session: " + ex.Message, ex);
        }
    }

    public async Task<GameSession> LoadAsync(string id)
    {
        try
        {
            var guid = Guid.Parse(id);

            var session = await _dbContext.GameSessions
                              .Include(gs => gs.InPlayConf)
                              .AsNoTracking()
                              .FirstOrDefaultAsync(gs => gs.Id == guid)
                          ?? throw new KeyNotFoundException($"GameSession {id} not found.");

            var ipc = session.InPlayConf!;
            session.Config = new GameConfiguration
            {
                BoardWidth = ipc.BoardWidth,
                BoardHeight = ipc.BoardHeight,
                WinCondition = ipc.WinCondition,
                IsCylindrical = ipc.IsCylindrical,
                Player1Color = ipc.Player1Color,
                Player2Color = ipc.Player2Color,
                P1Type = ipc.P1Type,
                P2Type = ipc.P2Type
            };
            session.Config.RecomputeHash();

            // ---  Explicit reconstruction of the board ---
            session.RestoreBoardFromFlat(session.SerializedBoard, ipc.BoardWidth, ipc.BoardHeight);

            return session;
        }
        catch (Exception ex)
        {
            // Log the exception here if needed
            throw new Exception("Failed to load game session asynchronously: " + ex.Message, ex);
        }
    }

    public void Delete(string id)
    {
        try
        {
            var guid = Guid.Parse(id);
            var session = _dbContext.GameSessions
                .FirstOrDefault(gs => gs.Id == guid);

            if (session == null) return;

            _dbContext.GameSessions.Remove(session);
            _dbContext.SaveChanges();
            CleanupOrphanInPlayConfs();
        }
        catch (Exception ex)
        {
            // Log the exception here if needed
            throw new Exception("Failed to delete game session: " + ex.Message, ex);
        }
    }

    public async Task DeleteAsync(string id)
    {
        try
        {
            var guid = Guid.Parse(id);
            var session = await _dbContext.GameSessions
                .FirstOrDefaultAsync(gs => gs.Id == guid);

            if (session == null) return;
            _dbContext.GameSessions.Remove(session);
            await _dbContext.SaveChangesAsync();
            await CleanupOrphanInPlayConfsAsync();
        }
        catch (Exception ex)
        {
            // Log the exception here if needed
            throw new Exception("Failed to delete game session asynchronously: " + ex.Message, ex);
        }
    }

    private void CleanupOrphanInPlayConfs()
    {
        try
        {
            var orphans = _dbContext.InPlayConfs
                .Where(ipc => !_dbContext.GameSessions.Any(gs => gs.InPlayConfId == ipc.Id))
                .ToList();

            if (orphans.Count <= 0) return; //might be unneccessary
            _dbContext.InPlayConfs.RemoveRange(orphans);
            _dbContext.SaveChanges();
        }
        catch (Exception ex)
        {
            // Log the exception here if needed
            throw new Exception("Failed to cleanup orphan InPlayConfs: " + ex.Message, ex);
        }
    }

    //This approach should be faster look into it more and then change others as well,
    private async Task CleanupOrphanInPlayConfsAsync()
    {
        try
        {
            await _dbContext.InPlayConfs
                .Where(ipc => !_dbContext.GameSessions.Any(gs => gs.InPlayConfId == ipc.Id))
                .ExecuteDeleteAsync();
        }
        catch (Exception ex)
        {
            // Log the exception here if needed
            throw new Exception("Failed to cleanup orphan InPlayConfs asynchronously: " + ex.Message, ex);
        }
    }
}