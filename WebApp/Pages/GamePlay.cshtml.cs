using BLL;
using DataAccessLayer;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApp.Pages;
// TODO: works if new game if not then gg wp
public class GamePlay : PageModel
{
    private readonly IRepository<GameConfiguration> _configRepo;

    public GamePlay(IRepository<GameConfiguration> configRepo)
    {
        _configRepo = configRepo;
    }

    public string GameId { get; set; } = default!;
    public GameBrain GameBrain { get; set; } = default!;
    
    public void OnGet(string id, int? move)
    {
        GameId = id;
        
        var conf = _configRepo.Load(id);
        var session = new GameSession(conf);
        GameBrain = new GameBrain(session);
        // restore state
        if (move.HasValue)
        {
            int targetRow = GameBrain.GetNextEmptyRow(move.Value);
            GameBrain.CommitMove(move.Value, targetRow);
            // save state
        }
    }
}