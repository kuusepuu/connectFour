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
    public string? ViewMessage { get; set; }

    public async Task OnGetAsync(string id, int? move)
    {
        GameId = id;
        
        var session = await _sessionRepo.LoadAsync(id);
        if (session.IsFinished)
        {
            GameBrain = new GameBrain(session);
            //TODO: put right player not number
            ViewMessage = session.Winner != null
                ? $"Game over! Winner: {session.Winner}"
                : "Game over! It's a tie!";
            
            return;
        }
        GameBrain = new GameBrain(session);
        if (move.HasValue)
        {
            int targetRow = GameBrain.GetNextEmptyRow(move.Value);
            GameBrain.CommitMove(move.Value, targetRow);
            GameBrain.CheckWinner(move.Value,  targetRow);
            
            await _sessionRepo.SaveAsync(session);
        }
    }
}