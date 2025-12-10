using System.Numerics;

namespace BLL;

public class AiLogic
{
    private const int WIN_SCORE = 1000000;
    private const int LOSE_SCORE = -1000000;
    private const int DRAW_SCORE = 0;

    // Zobrist hashing for transposition table
    private readonly ulong[] _zobristTable;
    private readonly Dictionary<ulong, (int score, int depth, NodeType nodeType)> _transpositionTable = new();
    private ulong _currentHash;

    // Killer moves for move ordering (two per depth)
    private readonly int[,] _killerMoves = new int[100, 2];

    // Current board dimensions for proper hash calculation
    private int _currentWidth = 7;
    private int _currentHeight = 6;

    // History heuristic for move ordering
    private readonly int[,] _historyTable;

    // Node type enumeration for transposition table
    private enum NodeType
    {
        Exact,
        LowerBound,
        UpperBound
    }

    // Center column preference
    private int GetCenterColumn(GameConfiguration config) => config.BoardWidth / 2;

    // Time management
    private DateTime _searchStartTime;
    private int _maxSearchTime = 10000;

    /// <summary>
    /// Initializes a new instance of AiLogic with the given board dimensions
    /// </summary>
    /// <param name="maxWidth">Maximum board width</param>
    /// <param name="maxHeight">Maximum board height</param>
    public AiLogic(int maxWidth = 20, int maxHeight = 20)
    {
        // Allocate space for both players: [0..maxWidth*maxHeight-1] for Player1, [maxWidth*maxHeight..2*maxWidth*maxHeight-1] for Player2
        _zobristTable = new ulong[maxWidth * maxHeight * 2];
        _historyTable = new int[maxWidth, maxHeight];
        InitializeZobristTable();
        _currentHash = 0;
    }

    /// <summary>
    /// Initializes the Zobrist hash table with random values
    /// </summary>
    private void InitializeZobristTable()
    {
        var random = new Random(42); // Fixed seed for deterministic hashing
        for (int i = 0; i < _zobristTable.Length; i++)
        {
            _zobristTable[i] = (ulong)random.NextInt64();
        }
    }

    /// <summary>
    /// Gets the best move for the current player using minimax with alpha-beta pruning
    /// </summary>
    /// <param name="board">The current game board</param>
    /// <param name="config">Game configuration</param>
    /// <param name="player">The player to get move for (1 or 2)</param>
    /// <param name="maxDepth">Search depth for minimax</param>
    /// <returns>The column index of the best move</returns>
    public int GetBestMove(ECellState[,] board, GameConfiguration config, int player, int maxDepth = 7)
    {
        // Update current dimensions for proper hash calculation
        _currentWidth = config.BoardWidth;
        _currentHeight = config.BoardHeight;

        _searchStartTime = DateTime.Now;
        _transpositionTable.Clear();
        Array.Clear(_killerMoves, 0, _killerMoves.Length);
        Array.Clear(_historyTable, 0, _historyTable.Length);
        _currentHash = ComputeHash(board, player);

        // Check if board is full before attempting to find moves
        if (IsBoardFull(board, config))
            return -1;

        int bestColumn = -1;
        int alpha = int.MinValue;
        int beta = int.MaxValue;

        // Iterative deepening
        for (int depth = 1; depth <= maxDepth; depth++)
        {
            int bestScore = player == 1 ? int.MinValue : int.MaxValue;
            int currentBestColumn = bestColumn != -1 ? bestColumn : GetCenterColumn(config);

            // Try moves in order of preference
            var orderedColumns = GetOrderedColumns(board, config, -1, -1, player);

            foreach (int col in orderedColumns)
            {
                if (!IsColumnAvailable(board, col)) continue;

                int row = GetNextEmptyRow(board, config, col);
                if (row == -1) continue; // Skip if column is full

                board[col, row] = player == 1 ? ECellState.Player1 : ECellState.Player2;

                int score = Minimax(board, config, depth - 1, 3 - player, player, alpha, beta, col, row);

                board[col, row] = ECellState.Empty;

                // Update best move
                if (player == 1)
                {
                    if (score > bestScore)
                    {
                        bestScore = score;
                        currentBestColumn = col;
                        alpha = Math.Max(alpha, score);
                    }
                }
                else
                {
                    if (score < bestScore)
                    {
                        bestScore = score;
                        currentBestColumn = col;
                        beta = Math.Min(beta, score);
                    }
                }

                // Time check
                if ((DateTime.Now - _searchStartTime).TotalMilliseconds > _maxSearchTime)
                    break;
            }

            bestColumn = currentBestColumn;

            // Time check
            if ((DateTime.Now - _searchStartTime).TotalMilliseconds > _maxSearchTime)
                break;
        }

        return bestColumn;
    }

    /// <summary>
    /// Minimax algorithm with alpha-beta pruning
    /// </summary>
    /// <param name="board">Current board state</param>
    /// <param name="config">Game configuration</param>
    /// <param name="depth">Remaining search depth</param>
    /// <param name="currentPlayer">Current player to move (1 or 2)</param>
    /// <param name="maximizingPlayer">Player who is maximizing (1 or 2)</param>
    /// <param name="alpha">Alpha value for pruning</param>
    /// <param name="beta">Beta value for pruning</param>
    /// <param name="lastCol">Last column played (for optimization)</param>
    /// <param name="lastRow">Last row played (for optimization)</param>
    /// <returns>Evaluation score of the position</returns>
    private int Minimax(ECellState[,] board, GameConfiguration config, int depth, int currentPlayer,
        int maximizingPlayer, int alpha, int beta, int lastCol = -1, int lastRow = -1)
    {
        // Time check
        if ((DateTime.Now - _searchStartTime).TotalMilliseconds > _maxSearchTime)
            return EvaluateBoard(board, config, maximizingPlayer, lastCol, lastRow);

        // Check transposition table
        ulong hash = ComputeHash(board, currentPlayer);
        if (_transpositionTable.TryGetValue(hash, out var ttEntry) && ttEntry.depth >= depth)
            return ttEntry.score;

        // Check for terminal states
        var winner = CheckWinner(board, config, lastCol, lastRow);
        if (winner == maximizingPlayer)
            return WIN_SCORE;
        if (winner != 0 && winner != maximizingPlayer)
            return LOSE_SCORE;
        if (IsBoardFull(board, config))
            return DRAW_SCORE;
        if (depth == 0)
            return EvaluateBoard(board, config, maximizingPlayer, lastCol, lastRow);

        // Derive maximizing state from current player
        bool isMaximizing = currentPlayer == maximizingPlayer;
        int bestScore = isMaximizing ? int.MinValue : int.MaxValue;
        int bestColumn = -1;

        // Try moves in order of preference
        var orderedColumns = GetOrderedColumns(board, config, lastCol, lastRow, currentPlayer);

        foreach (int col in orderedColumns)
        {
            if (!IsColumnAvailable(board, col)) continue;

            int row = GetNextEmptyRow(board, config, col);
            if (row == -1) continue; // Safety check

            // Save current hash
            ulong oldHash = _currentHash;

            // Make move and update hash
            board[col, row] = currentPlayer == 1 ? ECellState.Player1 : ECellState.Player2;
            _currentHash = UpdateHashIncremental(_currentHash, col, row, currentPlayer, true, config);

            // Recursive search
            int eval = Minimax(board, config, depth - 1, 3 - currentPlayer, maximizingPlayer, alpha, beta, col, row);

            // Undo move and restore hash
            board[col, row] = ECellState.Empty;
            _currentHash = oldHash;


            if (isMaximizing)
            {
                if (eval > bestScore)
                {
                    bestScore = eval;
                    bestColumn = col;
                    alpha = Math.Max(alpha, eval);
                }
            }
            else
            {
                if (eval < bestScore)
                {
                    bestScore = eval;
                    bestColumn = col;
                    beta = Math.Min(beta, eval);
                }
            }

            if (beta <= alpha)
            {
                // Store killer move (two per depth)
                if (depth < 100)
                {
                    if (_killerMoves[depth, 0] != col)
                    {
                        _killerMoves[depth, 1] = _killerMoves[depth, 0];
                        _killerMoves[depth, 0] = col;
                    }
                }

                break;
            }
        }

        // Store in transposition table
        _transpositionTable[hash] = (bestScore, depth, NodeType.Exact);

        // Update history heuristic
        if (bestColumn != -1)
        {
            // Use the actual played row
            int playedRow = GetNextEmptyRow(board, config, bestColumn);
            if (playedRow >= 0 && playedRow < config.BoardHeight)
                _historyTable[bestColumn, playedRow] += depth * depth;
        }

        return bestScore;
    }

    /// <summary>
    /// Evaluates the current board position for the specified player
    /// </summary>
    /// <param name="board">Current board state</param>
    /// <param name="config">Game configuration</param>
    /// <param name="player">Player to evaluate for</param>
    /// <param name="lastCol">Last column played (for optimization)</param>
    /// <param name="lastRow">Last row played (for optimization)</param>
    /// <returns>Score representing board strength</returns>
    private int EvaluateBoard(ECellState[,] board, GameConfiguration config, int player, int lastCol = -1,
        int lastRow = -1)
    {
        int score = 0;
        int centerColumn = GetCenterColumn(config);

        // Center column bonus
        for (int row = 0; row < config.BoardHeight; row++)
        {
            if (board[centerColumn, row] == (player == 1 ? ECellState.Player1 : ECellState.Player2))
                score += 100;
        }

        // If we have a last move, only evaluate windows near that position
        if (lastCol != -1 && lastRow != -1)
        {
            // Evaluate windows around the last move position
            // Horizontal windows
            for (int col = Math.Max(0, lastCol - config.WinCondition + 1);
                 col <= Math.Min(config.BoardWidth - config.WinCondition, lastCol);
                 col++)
            {
                score += EvaluateWindow(board, config, player, col, lastRow, 1, 0);
            }

            // Vertical windows
            for (int row = Math.Max(0, lastRow - config.WinCondition + 1);
                 row <= Math.Min(config.BoardHeight - config.WinCondition, lastRow);
                 row++)
            {
                score += EvaluateWindow(board, config, player, lastCol, row, 0, 1);
            }

            // Diagonal windows (positive slope)
            for (int offset = -config.WinCondition + 1; offset <= config.WinCondition - 1; offset++)
            {
                int col = lastCol + offset;
                int row = lastRow + offset;
                if (col >= 0 && col <= config.BoardWidth - config.WinCondition &&
                    row >= 0 && row <= config.BoardHeight - config.WinCondition)
                {
                    score += EvaluateWindow(board, config, player, col, row, 1, 1);
                }
            }

            // Diagonal windows (negative slope)
            for (int offset = -config.WinCondition + 1; offset <= config.WinCondition - 1; offset++)
            {
                int col = lastCol + offset;
                int row = lastRow - offset;
                if (col >= 0 && col <= config.BoardWidth - config.WinCondition &&
                    row >= config.WinCondition - 1 && row < config.BoardHeight)
                {
                    score += EvaluateWindow(board, config, player, col, row, 1, -1);
                }
            }
        }
        else
        {
            // Fallback to full evaluation if no last move
            // Evaluate horizontal positions
            for (int row = 0; row < config.BoardHeight; row++)
            {
                for (int col = 0; col <= config.BoardWidth - config.WinCondition; col++)
                {
                    score += EvaluateWindow(board, config, player, col, row, 1, 0);
                }
            }

            // Evaluate vertical positions
            for (int row = 0; row <= config.BoardHeight - config.WinCondition; row++)
            {
                for (int col = 0; col < config.BoardWidth; col++)
                {
                    score += EvaluateWindow(board, config, player, col, row, 0, 1);
                }
            }

            // Evaluate diagonal positions (positive slope)
            for (int row = 0; row <= config.BoardHeight - config.WinCondition; row++)
            {
                for (int col = 0; col <= config.BoardWidth - config.WinCondition; col++)
                {
                    score += EvaluateWindow(board, config, player, col, row, 1, 1);
                }
            }

            // Evaluate diagonal positions (negative slope)
            for (int row = config.WinCondition - 1; row < config.BoardHeight; row++)
            {
                for (int col = 0; col <= config.BoardWidth - config.WinCondition; col++)
                {
                    score += EvaluateWindow(board, config, player, col, row, 1, -1);
                }
            }
        }

        return score;
    }

    /// <summary>
    /// Evaluates a window of cells for potential winning combinations
    /// </summary>
    /// <param name="board">Current board state</param>
    /// <param name="config">Game configuration</param>
    /// <param name="player">Player to evaluate for</param>
    /// <param name="startCol">Starting column</param>
    /// <param name="startRow">Starting row</param>
    /// <param name="deltaCol">Column increment</param>
    /// <param name="deltaRow">Row increment</param>
    /// <returns>Score for this window</returns>
    private int EvaluateWindow(ECellState[,] board, GameConfiguration config, int player, int startCol, int startRow,
        int deltaCol, int deltaRow)
    {
        int score = 0;
        int playerCount = 0;
        int opponentCount = 0;
        int emptyCount = 0;

        int col = startCol;
        int row = startRow;

        for (int i = 0; i < config.WinCondition; i++)
        {
            if (col < 0 || col >= config.BoardWidth || row < 0 || row >= config.BoardHeight)
            {
                // Out of bounds - treat as empty
                emptyCount++;
            }
            else
            {
                var cell = board[col, row];
                if (cell == ECellState.Empty)
                {
                    emptyCount++;
                }
                else if ((cell == ECellState.Player1 && player == 1) || (cell == ECellState.Player2 && player == 2))
                {
                    playerCount++;
                }
                else
                {
                    opponentCount++;
                }
            }

            col += deltaCol;
            row += deltaRow;
        }

        // Score based on the window composition
        if (playerCount == config.WinCondition)
        {
            score += WIN_SCORE; // Winning position
        }
        else if (playerCount == config.WinCondition - 1 && emptyCount == 1)
        {
            score += 100000; // Immediate threat - highest priority
        }
        else if (opponentCount == config.WinCondition - 1 && emptyCount == 1)
        {
            score += 500000; // Block immediate opponent threat - very high priority
        }
        else if (playerCount == config.WinCondition - 2 && emptyCount == 2)
        {
            score += 10000; // Moderate threat
        }
        else if (opponentCount == config.WinCondition - 2 && emptyCount == 2)
        {
            score += 5000; // Block moderate opponent threat
        }
        else if (playerCount == config.WinCondition - 3 && emptyCount == 3)
        {
            score += 1000; // Early threat
        }

        return score;
    }

    /// <summary>
    /// Checks if a column is available for placing a piece
    /// </summary>
    /// <param name="board">Current board state</param>
    /// <param name="col">Column to check</param>
    /// <returns>True if column is available, false otherwise</returns>
    private bool IsColumnAvailable(ECellState[,] board, int col)
    {
        return board[col, 0] == ECellState.Empty;
    }

    /// <summary>
    /// Gets columns ordered by preference for move ordering
    /// </summary>
    private IEnumerable<int> GetOrderedColumns(ECellState[,] board, GameConfiguration config, int lastCol = -1,
        int lastRow = -1, int currentPlayer = 1)
    {
        var columns = new List<(int col, int score, int priority)>();
        int center = GetCenterColumn(config);

        for (int col = 0; col < config.BoardWidth; col++)
        {
            if (!IsColumnAvailable(board, col)) continue;

            int score = 0;
            int priority = 0;

            // Check for immediate threats first (highest priority)
            int immediateThreatScore = CheckImmediateThreat(board, config, col, currentPlayer);
            if (immediateThreatScore > 0)
            {
                score = immediateThreatScore;
                priority = 3; // Highest priority
            }
            else
            {
                // Check for killer moves (second priority)
                bool isKillerMove = false;
                for (int d = 0; d < 100; d++)
                {
                    if (_killerMoves[d, 0] == col || _killerMoves[d, 1] == col)
                    {
                        score = 50000; // High priority for killer moves
                        priority = 2;
                        isKillerMove = true;
                        break;
                    }
                }

                // If not a killer move, apply other heuristics
                if (!isKillerMove)
                {
                    // History heuristic (third priority)
                    int row = GetNextEmptyRow(board, config, col);
                    if (row >= 0)
                    {
                        score = _historyTable[col, row] * 10; // Multiplier for history heuristic
                        priority = 1;
                    }
                    else
                    {
                        // Center preference (lowest priority)
                        int distanceFromCenter = Math.Abs(col - center);
                        score = (config.BoardWidth / 2 - distanceFromCenter) * 5; // Reduced weight
                        priority = 0;
                    }
                }
            }

            columns.Add((col, score, priority));
        }

        // Sort by priority first, then by score descending
        columns.Sort((a, b) =>
        {
            int priorityComparison = b.priority.CompareTo(a.priority);
            if (priorityComparison != 0) return priorityComparison;
            return b.score.CompareTo(a.score);
        });

        foreach (var (col, _, _) in columns)
            yield return col;
    }

    /// <summary>
    /// Checks if placing a piece in the given column would block an immediate opponent threat
    /// or create a winning move for the current player
    /// </summary>
    private int CheckImmediateThreat(ECellState[,] board, GameConfiguration config, int col, int currentPlayer)
    {
        int row = GetNextEmptyRow(board, config, col);
        if (row == -1) return 0;

        // Check if current player would win by placing in this column
        var currentPlayerState = currentPlayer == 1 ? ECellState.Player1 : ECellState.Player2;
        board[col, row] = currentPlayerState;
        var winner = CheckWinner(board, config, col, row);
        board[col, row] = ECellState.Empty;

        if (winner == currentPlayer)
        {
            // Current player can win - highest priority
            return 1000000;
        }

        // Check if opponent would win by placing in this column
        var opponentState = currentPlayer == 1 ? ECellState.Player2 : ECellState.Player1;
        board[col, row] = opponentState;
        winner = CheckWinner(board, config, col, row);
        board[col, row] = ECellState.Empty;

        if (winner == (currentPlayer == 1 ? 2 : 1))
        {
            // Opponent can win - blocking is critical
            return 500000;
        }

        return 0;
    }

    /// <summary>
    /// Computes Zobrist hash for the current board position including side-to-move
    /// </summary>
    private ulong ComputeHash(ECellState[,] board, int currentPlayer)
    {
        // Use incremental hash when available, otherwise compute from scratch
        if (_currentHash != 0)
        {
            return _currentHash;
        }

        ulong hash = 0;
        int width = board.GetLength(0);
        int height = board.GetLength(1);

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                var cell = board[x, y];
                if (cell != ECellState.Empty)
                {
                    // Calculate index: [0..width*height-1] for Player1, [width*height..2*width*height-1] for Player2
                    int index = x + y * width + (cell == ECellState.Player1 ? 0 : width * height);
                    hash ^= _zobristTable[index];
                }
            }
        }

        // Include side-to-move in hash to prevent collisions
        if (currentPlayer == 2)
            hash ^= 0x9E3779B97F4A7C15UL;

        return hash;
    }

    /// <summary>
    /// Updates the hash incrementally when a move is made
    /// </summary>
    private ulong UpdateHashIncremental(ulong currentHash, int col, int row, int player, bool add,
        GameConfiguration config)
    {
        // Use current dimensions instead of config to ensure consistency
        int width = _currentWidth;
        int height = _currentHeight;
        int index = col + row * width + (player == 1 ? 0 : width * height);

        if (index >= 0 && index < _zobristTable.Length)
        {
            return currentHash ^ _zobristTable[index];
        }

        // Fallback: recompute hash from scratch if index is out of bounds
        // We can't access config.Board, so just return current hash
        return currentHash;
    }

    /// <summary>
    /// Gets the next empty row in a column
    /// </summary>
    /// <param name="board">Current board state</param>
    /// <param name="config">Game configuration</param>
    /// <param name="col">Column to check</param>
    /// <returns>Row index of next empty slot, or -1 if column is full</returns>
    private int GetNextEmptyRow(ECellState[,] board, GameConfiguration config, int col)
    {
        for (int row = config.BoardHeight - 1; row >= 0; row--)
        {
            if (board[col, row] == ECellState.Empty)
                return row;
        }

        return -1;
    }

    /// <summary>
    /// Fast terminal state detection - checks around last move only
    /// </summary>
    private int CheckWinner(ECellState[,] board, GameConfiguration config, int lastCol = -1, int lastRow = -1)
    {
        // If no last move specified, check all board (fallback)
        if (lastCol == -1 || lastRow == -1)
        {
            var directions = new (int dx, int dy)[] { (1, 0), (0, 1), (1, 1), (1, -1) };

            for (int y = 0; y < config.BoardHeight; y++)
            {
                for (int x = 0; x < config.BoardWidth; x++)
                {
                    if (board[x, y] == ECellState.Empty)
                        continue;

                    var player = board[x, y];
                    int playerNum = player == ECellState.Player1 ? 1 : 2;

                    foreach (var (dx, dy) in directions)
                    {
                        int count = 1;

                        // Check in positive direction
                        int nx = x + dx;
                        int ny = y + dy;
                        while (nx >= 0 && nx < config.BoardWidth && ny >= 0 && ny < config.BoardHeight &&
                               board[nx, ny] == player)
                        {
                            count++;
                            nx += dx;
                            ny += dy;
                        }

                        // Check in negative direction
                        nx = x - dx;
                        ny = y - dy;
                        while (nx >= 0 && nx < config.BoardWidth && ny >= 0 && ny < config.BoardHeight &&
                               board[nx, ny] == player)
                        {
                            count++;
                            nx -= dx;
                            ny -= dy;
                        }

                        if (count >= config.WinCondition)
                            return playerNum;
                    }
                }
            }
        }
        else
        {
            // Focus on lines passing through the last move
            var player = board[lastCol, lastRow];
            if (player == ECellState.Empty)
                return 0;

            int playerNum = player == ECellState.Player1 ? 1 : 2;
            var directions = new (int dx, int dy)[] { (1, 0), (0, 1), (1, 1), (1, -1) };

            foreach (var (dx, dy) in directions)
            {
                int count = 1;

                // Check in positive direction
                int nx = lastCol + dx;
                int ny = lastRow + dy;
                while (nx >= 0 && nx < config.BoardWidth && ny >= 0 && ny < config.BoardHeight &&
                       board[nx, ny] == player)
                {
                    count++;
                    nx += dx;
                    ny += dy;
                }

                // Check in negative direction
                nx = lastCol - dx;
                ny = lastRow - dy;
                while (nx >= 0 && nx < config.BoardWidth && ny >= 0 && ny < config.BoardHeight &&
                       board[nx, ny] == player)
                {
                    count++;
                    nx -= dx;
                    ny -= dy;
                }

                if (count >= config.WinCondition)
                    return playerNum;
            }
        }

        return 0; // No winner
    }

    /// <summary>
    /// Checks if the board is full
    /// </summary>
    /// <param name="board">Current board state</param>
    /// <param name="config">Game configuration</param>
    /// <returns>True if board is full, false otherwise</returns>
    private bool IsBoardFull(ECellState[,] board, GameConfiguration config)
    {
        for (int x = 0; x < config.BoardWidth; x++)
            if (board[x, 0] == ECellState.Empty)
                return false;
        return true;
    }
}