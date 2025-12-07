using Microsoft.AspNetCore.SignalR;
using DataAccessLayer;
using BLL;
using System.Collections.Concurrent;

namespace WebApp.Hubs;

public class GameHub : Hub
{
    private readonly IRepository<GameSession> _sessionRepo;

    public GameHub(IRepository<GameSession> sessionRepo)
    {
        _sessionRepo = sessionRepo;
    }

    // Join a game (no fancy reconnect logic)
    public async Task JoinGame(string gameId)
    {
        var session = await _sessionRepo.LoadAsync(gameId);
        if (session == null)
        {
            await Clients.Caller.SendAsync("Error", "Game not found");
            return;
        }

        // Add player to SignalR group
        await Groups.AddToGroupAsync(Context.ConnectionId, gameId);

        // Send current game state to the caller
        await Clients.Caller.SendAsync("GameJoined", new
        {
            board = session.ToJaggedArray(),
            currentPlayer = session.CurrentPlayer,
            isFinished = session.IsFinished,
            winner = session.Winner
        });
    }

    // Make a move
    public async Task MakeMove(string gameId, int column)
    {
        var session = await _sessionRepo.LoadAsync(gameId);
        if (session == null || session.IsFinished)
        {
            await Clients.Caller.SendAsync("Error", "Invalid move");
            return;
        }

        var gameBrain = new GameBrain(session);
        int row = gameBrain.GetNextEmptyRow(column);
        if (row == -1) return; // Column full

        gameBrain.CommitMove(column, row);
        var winner = gameBrain.CheckWinner(column, row);

        if (winner == ECellState.Empty && gameBrain.IsBoardFull())
        {
            session.IsFinished = true;
            session.Winner = null;
        }

        // Persist game state
        await _sessionRepo.SaveAsync(session);

        // Broadcast updated game state to all clients in the group
        await Clients.Group(gameId).SendAsync("GameStateChanged", new
        {
            board = session.ToJaggedArray(),
            currentPlayer = session.CurrentPlayer,
            isFinished = session.IsFinished,
            winner = session.Winner
        });
    }
}
