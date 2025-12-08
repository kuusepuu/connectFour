using BLL;
using DataAccessLayer;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace WebApp.Pages;
[IgnoreAntiforgeryToken]
public class GamePlay : PageModel
{
    private readonly IRepository<GameSession> _sessionRepo;

    public GamePlay(IRepository<GameSession> sessionRepo)
    {
        _sessionRepo = sessionRepo;
    }


    public string GameId { get; set; } = default!;
    public string GameLink { get; set; } = default!;
    public string MultiplayerLink { get; set; } = default!;
    public bool IsMultiplayerEnabled { get; set; } = false;
    public GameBrain GameBrain { get; set; } = default!;
    public string? ViewMessage { get; set; }

    public async Task<IActionResult> OnGetAsync(string id)
    {
        GameId = id;

        // Generate full game link
        var request = HttpContext.Request;
        GameLink = $"{request.Scheme}://{request.Host}/GamePlay?id={GameId}";
        MultiplayerLink = $"{request.Scheme}://{request.Host}/GamePlay?id={GameId}&multiplayer=true";
        
        // Check if multiplayer parameter is present in URL
        var multiplayerParam = request.Query["multiplayer"];
        IsMultiplayerEnabled = multiplayerParam == "true";

        try
        {
            var session = await _sessionRepo.LoadAsync(id);
            
            GameBrain = new GameBrain(session);
            
            if (session.IsFinished)
            {
                ViewMessage = session.Winner != null
                    ? $"Game over! Winner: Player {session.Winner}"
                    : "Game over! It's a tie!";
            }
        }
        catch (Exception ex)
        {
            ViewMessage = $"Error loading game: {ex.Message}";
            return Page();
        }

        return Page();
    }
    
    public async Task<IActionResult> OnPostMoveAsync([FromQuery] string id, [FromQuery] int column)
    {
        var session = await _sessionRepo.LoadAsync(id);
        
        if (session.IsFinished)
        {
            return new JsonResult(new { success = false});
        }
        
        GameBrain gameBrain = new GameBrain(session);
        int targetRow = gameBrain.GetNextEmptyRow(column);
        
        if (targetRow == -1)
        {
            return new JsonResult(new { success = false});
        }

        gameBrain.CommitMove(column, targetRow);
        ECellState winner = gameBrain.CheckWinner(column, targetRow);
        
        // Check for tie game
        if (winner == ECellState.Empty && gameBrain.IsBoardFull())
        {
            session.IsFinished = true;
            session.Winner = null; // Tie game
        }
        
        await _sessionRepo.SaveAsync(session);

        return new JsonResult(new { success = true, winner = session.Winner,
            isFinished = session.IsFinished,
            currentPlayer = session.CurrentPlayer,
            board = session.ToJaggedArray() });
    }
    
    public async Task<IActionResult> OnPostSaveNewAsync([FromQuery] string id, [FromQuery] string name)
    {
        try
        {
            var session = await _sessionRepo.LoadAsync(id);
            
            //TODO: doing it like this right now for safety
            //but think of a better method for future for saving names
            //sub optimal
            var newSession = new GameSession()
            {
                Name = name + " " + session.Name,
                SerializedBoard = session.SerializedBoard,
                CurrentPlayer = session.CurrentPlayer,
                IsFinished = session.IsFinished,
                MoveCount = session.MoveCount,
                Winner = session.Winner,
                Config = session.Config,
                Board = session.Board
            };
            
            // Save as new game
            await _sessionRepo.SaveNewAsync(newSession);
        
            return new JsonResult(new { success = true});
        }
        catch (Exception ex)
        {
            return new JsonResult(new { success = false, error = ex.Message });
        }
    }

}