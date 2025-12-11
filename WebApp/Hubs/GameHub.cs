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
    private static readonly ConcurrentDictionary<string, bool> _multiplayerEnabled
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

        // Prevent AI games from using multiplayer
        if (session.Config.P1Type != EPlayerType.Human || session.Config.P2Type != EPlayerType.Human)
        {
            await Clients.Caller.SendAsync("Error", "Multiplayer is not available for games with AI players");
            return;
        }

        await Groups.AddToGroupAsync(Context.ConnectionId, gameId);

        var players = _gamePlayers.GetOrAdd(gameId, _ => new List<string>());

        int playerNumber;

        lock (players)
        {
            // Remove any existing connection for this client (reconnection scenario)
            players.RemoveAll(id => id == Context.ConnectionId);
            players.Add(Context.ConnectionId);

            playerNumber = players.IndexOf(Context.ConnectionId) + 1;
        }

        if (playerNumber > 2)
        {
            await Clients.Caller.SendAsync("Error", "Game is full");
            return;
        }

        // Mark multiplayer as enabled when first player joins
        _multiplayerEnabled[gameId] = true;

        // Ensure game is properly initialized
        if (session.CurrentPlayer == 0)
        {
            session.CurrentPlayer = 1; // Start with player 1
            await _sessionRepo.SaveAsync(session);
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
        
        // Notify when game is ready to start
        if (playerNumber == 2)
        {
            await Clients.Group(gameId).SendAsync("GameReady", new
            {
                message = "Game is ready! Player 2 has joined. " +
                         (session.CurrentPlayer == 1 ? "Player 1's turn." : "Player 2's turn.")
            });
        }
        
        // Notify that multiplayer is now enabled
        await Clients.Group(gameId).SendAsync("MultiplayerEnabled", new
        {
            message = "Multiplayer mode is now active!"
        });
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        // Clean up when a client disconnects
        foreach (var gameId in _gamePlayers.Keys)
        {
            if (_gamePlayers.TryGetValue(gameId, out var players))
            {
                lock (players)
                {
                    players.RemoveAll(id => id == Context.ConnectionId);
                    
                    // If no players left, mark multiplayer as disabled
                    if (players.Count == 0)
                    {
                        _multiplayerEnabled.TryRemove(gameId, out _);
                        _gamePlayers.TryRemove(gameId, out _);
                    }
                }
            }
        }

        await base.OnDisconnectedAsync(exception);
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
