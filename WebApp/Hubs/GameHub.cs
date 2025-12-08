using Microsoft.AspNetCore.SignalR;
using DataAccessLayer;
using BLL;
using System.Collections.Concurrent;

namespace WebApp.Hubs;

public class GameHub : Hub
{
    private readonly IRepository<GameSession> _sessionRepo;
    private static readonly ConcurrentDictionary<string, List<string>> _gamePlayers
        = new();

    public GameHub(IRepository<GameSession> sessionRepo)
    {
        _sessionRepo = sessionRepo;
    }

    public async Task JoinGame(string gameId)
    {
        var session = await _sessionRepo.LoadAsync(gameId);
        if (session == null)
        {
            await Clients.Caller.SendAsync("Error", "Game not found");
            return;
        }

        await Groups.AddToGroupAsync(Context.ConnectionId, gameId);

        var players = _gamePlayers.GetOrAdd(gameId, _ => new List<string>());

        int playerNumber;

        lock (players)
        {
            if (!players.Contains(Context.ConnectionId))
                players.Add(Context.ConnectionId);

            playerNumber = players.IndexOf(Context.ConnectionId) + 1;
        }

        if (playerNumber > 2)
        {
            await Clients.Caller.SendAsync("Error", "Game is full");
            return;
        }

        await Clients.Caller.SendAsync("GameJoined", new
        {
            board = session.ToJaggedArray(),
            currentPlayer = session.CurrentPlayer,
            isFinished = session.IsFinished,
            winner = session.Winner,
            playerNumber = playerNumber
        });

        await Clients.Group(gameId).SendAsync("PlayerJoined", playerNumber);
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
        
        if (!_gamePlayers.TryGetValue(gameId, out var players))
            return;

        var playerIndex = players.IndexOf(Context.ConnectionId);
        var playerNumber = playerIndex + 1;

        if (playerNumber != session.CurrentPlayer)
        {
            await Clients.Caller.SendAsync("Error", "Not your turn");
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
