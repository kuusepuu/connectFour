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
    private readonly AiLogic _aiLogic;

    public GamePlay(IRepository<GameSession> sessionRepo)
    {
        _sessionRepo = sessionRepo;
        _aiLogic = new AiLogic();
    }


    public string GameId { get; set; } = default!;
    public string GameLink { get; set; } = default!;
    public string MultiplayerLink { get; set; } = default!;
    public bool IsMultiplayerEnabled { get; set; } = false;
    public GameBrain GameBrain { get; set; } = default!;
    public string? ViewMessage { get; set; }
    
    // AI-related properties
    public bool IsPlayer1Ai { get; set; } = false;
    public bool IsPlayer2Ai { get; set; } = false;
    public bool HasAnyAiPlayer { get; set; } = false;
    public EPlayerType Player1Type { get; set; } = EPlayerType.Human;
    public EPlayerType Player2Type { get; set; } = EPlayerType.Human;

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
            
            // Detect AI players
            Player1Type = session.Config.P1Type;
            Player2Type = session.Config.P2Type;
            IsPlayer1Ai = Player1Type != EPlayerType.Human;
            IsPlayer2Ai = Player2Type != EPlayerType.Human;
            HasAnyAiPlayer = IsPlayer1Ai || IsPlayer2Ai;
            
            // Auto-disable multiplayer if AI players are present
            if (HasAnyAiPlayer)
            {
                IsMultiplayerEnabled = false;
            }
            
            if (session.IsFinished)
            {
                ViewMessage = session.Winner != null
                    ? $"Game over! Winner: Player {session.Winner}"
                    : "Game over! It's a tie!";
            }
            
            // If it's currently an AI player's turn, mark it for client-side handling
            // The actual AI move will be triggered by JavaScript after the page loads
            if (!session.IsFinished && ShouldTriggerAiMove(session))
            {
                // Don't trigger AI move here - let JavaScript handle it after page loads
                // This prevents blocking the page load
            }
        }
        catch (Exception ex)
        {
            ViewMessage = $"Error loading game: {ex.Message}";
            return Page();
        }

        return Page();
    }
    
    private bool ShouldTriggerAiMove(GameSession session)
    {
        // Check if current player is AI and game is not finished
        return session.CurrentPlayer == 1 ? IsPlayer1Ai : IsPlayer2Ai;
    }
    
    public async Task<IActionResult> OnPostMoveAsync([FromQuery] string id, [FromQuery] int column)
    {
        var session = await _sessionRepo.LoadAsync(id);
        
        IsPlayer1Ai = session.Config.P1Type != EPlayerType.Human;
        IsPlayer2Ai = session.Config.P2Type != EPlayerType.Human;
        
        if (session.IsFinished)
        {
            return new JsonResult(new { success = false});
        }
        
        // Don't allow moves if current player is AI
        var currentPlayerIsAi = session.CurrentPlayer == 1 ? IsPlayer1Ai : IsPlayer2Ai;
        if (currentPlayerIsAi)
        {
            return new JsonResult(new { success = false, error = "AI player's turn" });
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
        
        // If next player is AI, mark it for client-side handling
        bool shouldTriggerAi = !session.IsFinished && ShouldTriggerAiMove(session);

        return new JsonResult(new { success = true, winner = session.Winner,
            isFinished = session.IsFinished,
            currentPlayer = session.CurrentPlayer,
            board = session.ToJaggedArray(),
            shouldTriggerAi = shouldTriggerAi });
    }
    
    public async Task<IActionResult> OnPostAiMoveAsync([FromQuery] string id)
    {
        try
        {
            var session = await _sessionRepo.LoadAsync(id);
            
            // Check if it's currently an AI player's turn
            var currentPlayerType = session.CurrentPlayer == 1 ? session.Config.P1Type : session.Config.P2Type;
            
            if (session.IsFinished || currentPlayerType == EPlayerType.Human)
            {
                return new JsonResult(new { success = false, error = "Not AI's turn or game finished" });
            }
            
            var gameBrain = new GameBrain(session);
            var config = session.Config;
            var board = gameBrain.GetBoard();
            
            // Determine AI difficulty depth
            var aiDepth = currentPlayerType.GetAiDepth();
            
            // Get AI move
            var aiColumn = _aiLogic.GetBestMove(board, config, session.CurrentPlayer, aiDepth);
            
            if (aiColumn >= 0)
            {
                // Make the AI move
                var targetRow = gameBrain.GetNextEmptyRow(aiColumn);
                if (targetRow >= 0)
                {
                    gameBrain.CommitMove(aiColumn, targetRow);
                    var winner = gameBrain.CheckWinner(aiColumn, targetRow);
                    
                    // Check for tie game
                    if (winner == ECellState.Empty && gameBrain.IsBoardFull())
                    {
                        session.IsFinished = true;
                        session.Winner = null; // Tie game
                    }
                    
                    await _sessionRepo.SaveAsync(session);
                    
                    return new JsonResult(new {
                        success = true,
                        winner = session.Winner,
                        isFinished = session.IsFinished,
                        currentPlayer = session.CurrentPlayer,
                        board = session.ToJaggedArray(),
                        aiColumn = aiColumn,
                        aiRow = targetRow
                    });
                }
            }
            
            return new JsonResult(new { success = false, error = "AI move failed" });
        }
        catch (Exception ex)
        {
            return new JsonResult(new { success = false, error = ex.Message });
        }
    }
    
    public async Task<IActionResult> OnPostSaveNewAsync([FromQuery] string id, [FromQuery] string name)
    {
        try
        {
            var session = await _sessionRepo.LoadAsync(id);
            
            // Save as new game
            await _sessionRepo.SaveNewAsync(session, name);
        
            return new JsonResult(new { success = true});
        }
        catch (Exception ex)
        {
            return new JsonResult(new { success = false, error = ex.Message });
        }
    }

}