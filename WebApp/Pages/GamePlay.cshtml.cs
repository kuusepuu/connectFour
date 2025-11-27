using BLL;
using DataAccessLayer;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApp.Pages;
// TODO: works if new game if not then gg wp
public class GamePlay : PageModel
{
    private readonly IRepository<GameSession> _sessionRepo;

    public GamePlay(IRepository<GameSession> sessionRepo)
    {
        _sessionRepo = sessionRepo;
    }

    public string GameId { get; set; } = default!;
    public GameBrain GameBrain { get; set; } = default!;
    
    public void OnGet(string id, int? move)
    {
        GameId = id;
        
        var session = _sessionRepo.Load(id);
        GameBrain = new GameBrain(session);
        // restore state
        if (move.HasValue)
        {
            int targetRow = GameBrain.GetNextEmptyRow(move.Value);
            GameBrain.CommitMove(move.Value, targetRow);
            GameBrain.CheckWinner(move.Value,  targetRow);
            
            _sessionRepo.Save(session);
        }
    }
}