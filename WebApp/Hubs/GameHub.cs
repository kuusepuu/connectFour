using Microsoft.AspNetCore.SignalR;
using DataAccessLayer;
using BLL;
using System.Collections.Concurrent;

namespace WebApp.Hubs;

public class GameHub : Hub
{
    private readonly IRepository<GameSession> _sessionRepo;

    // gameId -> playerNumber (1 or 2) -> (playerId, connectionId)
    private static readonly ConcurrentDictionary<string, Dictionary<int, (string? playerId, string? connectionId)>> _gamePlayers
        = new();

    private static readonly ConcurrentDictionary<string, bool> _multiplayerEnabled
        = new();

    public GameHub(IRepository<GameSession> sessionRepo)
    {
        _sessionRepo = sessionRepo;
    }

    public async Task JoinGame(string gameId, string playerId)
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

        var players = _gamePlayers.GetOrAdd(gameId, _ => new Dictionary<int, (string?, string?)>
        {
            {1, (null, null)},
            {2, (null, null)}
        });

        int playerNumber;

        lock (players)
        {
            // Check if this playerId is already in a slot
            var existingSlot = players.FirstOrDefault(p => p.Value.playerId == playerId).Key;
            if (existingSlot != 0)
            {
                // Reconnect scenario: update connectionId
                players[existingSlot] = (playerId, Context.ConnectionId);
                playerNumber = existingSlot;
            }
            else
            {
                // Assign first empty slot
                var emptySlot = players.FirstOrDefault(p => p.Value.playerId == null).Key;
                if (emptySlot == 0)
                {
                    Clients.Caller.SendAsync("Error", "Game is full").Wait();
                    return;
                }

                players[emptySlot] = (playerId, Context.ConnectionId);
                playerNumber = emptySlot;
            }
        }

        // Mark multiplayer as enabled
        _multiplayerEnabled[gameId] = true;

        // Initialize game if first player
        if (session.CurrentPlayer == 0)
        {
            session.CurrentPlayer = 1;
            await _sessionRepo.SaveAsync(session);
        }

        // Send initial state to caller
        await Clients.Caller.SendAsync("GameJoined", new
        {
            board = session.ToJaggedArray(),
            currentPlayer = session.CurrentPlayer,
            isFinished = session.IsFinished,
            winner = session.Winner,
            playerNumber
        });

        await Clients.Group(gameId).SendAsync("PlayerJoined", playerNumber);

        if (_gamePlayers[gameId].Count(p => p.Value.playerId != null) == 2)
        {
            await Clients.Group(gameId).SendAsync("GameReady", new
            {
                message = $"Game is ready! " +
                          (session.CurrentPlayer == 1 ? "Player 1's turn." : "Player 2's turn.")
            });
        }

        await Clients.Group(gameId).SendAsync("MultiplayerEnabled", new
        {
            message = "Multiplayer mode is now active!"
        });
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        foreach (var gameId in _gamePlayers.Keys)
        {
            if (_gamePlayers.TryGetValue(gameId, out var players))
            {
                lock (players)
                {
                    // Find which slot had this connectionId and clear it
                    var slot = players.FirstOrDefault(p => p.Value.connectionId == Context.ConnectionId).Key;
                    if (slot != 0)
                    {
                        players[slot] = (null, null);
                    }

                    // If no players left, remove game entry
                    if (players.All(p => p.Value.playerId == null))
                    {
                        _multiplayerEnabled.TryRemove(gameId, out _);
                        _gamePlayers.TryRemove(gameId, out _);
                    }
                }
            }
        }

        await base.OnDisconnectedAsync(exception);
    }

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

        // Find which slot this connection is using
        var slotEntry = players.FirstOrDefault(p => p.Value.connectionId == Context.ConnectionId);
        if (slotEntry.Key == 0)
        {
            await Clients.Caller.SendAsync("Error", "Player not recognized");
            return;
        }

        var playerNumber = slotEntry.Key;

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

        await _sessionRepo.SaveAsync(session);

        await Clients.Group(gameId).SendAsync("GameStateChanged", new
        {
            board = session.ToJaggedArray(),
            currentPlayer = session.CurrentPlayer,
            isFinished = session.IsFinished,
            winner = session.Winner
        });
    }
    
    /*public async Task SwapPlayers(string gameId)
    {
        if (!_gamePlayers.TryGetValue(gameId, out var players))
            return;

        lock (players)
        {
            var p1 = players[1];
            var p2 = players[2];

            players[1] = p2;
            players[2] = p1;
        }

        await Clients.Group(gameId).SendAsync("PlayersSwapped");
    }*/
}
