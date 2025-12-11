using System;
using System.Collections.Generic;
using System.Linq;

namespace BLL
{
    public class AiLogic
    {
        private const int WIN_SCORE = 1000000;
        private const int LOSE_SCORE = -1000000;
        private const int DRAW_SCORE = 0;

        private static readonly (int dx, int dy)[] Directions = new (int, int)[]
        {
            (1, 0),   // Horizontal
            (0, 1),   // Vertical
            (1, 1),   // Diagonal down-right
            (1, -1)   // Diagonal up-right
        };
        
        private int DistanceToCenter(int col, int width, bool cylindrical)
        {
            int mid = width / 2;
            int direct = Math.Abs(col - mid);

            if (!cylindrical)
                return direct;

            // cylindrical: wrap around the edges
            return Math.Min(direct, width - direct);
        }

        public int GetBestMove(ECellState[,] board, GameConfiguration config, int player, int maxDepth = 6)
        {
            var validMoves = GetValidMoves(board, config);
            if (validMoves.Count == 0)
                return -1;

            // 1. Immediate winning move
            foreach (var move in validMoves)
            {
                var newBoard = MakeMove(board, config, move, player);
                if (CheckWinner(newBoard, config) == (player == 1 ? ECellState.Player1Wins : ECellState.Player2Wins))
                    return move;
            }

            // 2. Block opponent's immediate winning move
            int opponent = GetOpponent(player);
            foreach (var move in validMoves)
            {
                var newBoard = MakeMove(board, config, move, opponent);
                if (CheckWinner(newBoard, config) == (opponent == 1 ? ECellState.Player1Wins : ECellState.Player2Wins))
                    return move;
            }

            // 3. Check fork opportunities
            int forkMove = FindForkMove(board, config, player);
            if (forkMove != -1)
                return forkMove;

            // Adaptive depth
            int adaptiveDepth = GetAdaptiveDepth(board, config, maxDepth);

            // Move ordering
            validMoves.Sort((a, b) =>
                DistanceToCenter(a, config.BoardWidth, config.IsCylindrical)
                    .CompareTo(
                        DistanceToCenter(b, config.BoardWidth, config.IsCylindrical)
                    )
            );
            
            int bestMove = validMoves[0];
            int bestScore = int.MinValue;

            foreach (var move in validMoves)
            {
                var newBoard = MakeMove(board, config, move, player);
                int score = Minimax(newBoard, config, opponent, adaptiveDepth - 1, false, int.MinValue, int.MaxValue, player);
                if (score > bestScore)
                {
                    bestScore = score;
                    bestMove = move;
                }
            }

            return bestMove;
        }

        private int FindForkMove(ECellState[,] board, GameConfiguration config, int player)
        {
            var validMoves = GetValidMoves(board, config);
            foreach (var move in validMoves)
            {
                var newBoard = MakeMove(board, config, move, player);
                int threats = CountWinningOpportunities(newBoard, config, player);
                if (threats >= 2) // Fork: creates 2+ threats
                    return move;
            }
            return -1;
        }

        private int CountWinningOpportunities(ECellState[,] board, GameConfiguration config, int player)
        {
            int count = 0;
            var validMoves = GetValidMoves(board, config);
            foreach (var move in validMoves)
            {
                var tempBoard = MakeMove(board, config, move, player);
                var winner = CheckWinner(tempBoard, config);
                if (winner == (player == 1 ? ECellState.Player1Wins : ECellState.Player2Wins))
                    count++;
            }
            return count;
        }
        
        private int GetAdaptiveDepth(ECellState[,] board, GameConfiguration config, int maxDepth)
        {
            int totalCells = config.BoardWidth * config.BoardHeight;
            int filled = 0;
            foreach (var cell in board)
                if (cell != ECellState.Empty) filled++;

            double fillRatio = filled / (double)totalCells;

            if (config.BoardWidth * config.BoardHeight > 100)
            {
                if (fillRatio < 0.2) return Math.Min(3, maxDepth);
                if (fillRatio < 0.5) return Math.Min(4, maxDepth);
                return maxDepth;
            }

            return maxDepth;
        }

        private int Minimax(ECellState[,] board, GameConfiguration config, int currentPlayer, int depth, bool isMaximizing,
                            int alpha, int beta, int originalPlayer)
        {
            var winner = CheckWinner(board, config);
            if (winner != ECellState.Empty)
            {
                if (winner == ECellState.Player1Wins) return originalPlayer == 1 ? WIN_SCORE : LOSE_SCORE;
                if (winner == ECellState.Player2Wins) return originalPlayer == 2 ? WIN_SCORE : LOSE_SCORE;
            }

            if (depth == 0 || IsBoardFull(board, config))
                return EvaluateBoard(board, config, originalPlayer);

            var validMoves = GetValidMovesNearPieces(board, config);
            if (validMoves.Count == 0)
                return DRAW_SCORE;

            if (isMaximizing)
            {
                int maxEval = int.MinValue;
                foreach (var move in validMoves)
                {
                    var newBoard = MakeMove(board, config, move, currentPlayer);
                    int eval = Minimax(newBoard, config, GetOpponent(currentPlayer), depth - 1, false, alpha, beta, originalPlayer);
                    maxEval = Math.Max(maxEval, eval);
                    alpha = Math.Max(alpha, eval);
                    if (beta <= alpha) break;
                }
                return maxEval;
            }
            else
            {
                int minEval = int.MaxValue;
                foreach (var move in validMoves)
                {
                    var newBoard = MakeMove(board, config, move, currentPlayer);
                    int eval = Minimax(newBoard, config, GetOpponent(currentPlayer), depth - 1, true, alpha, beta, originalPlayer);
                    minEval = Math.Min(minEval, eval);
                    beta = Math.Min(beta, eval);
                    if (beta <= alpha) break;
                }
                return minEval;
            }
        }

        private int EvaluateBoard(ECellState[,] board, GameConfiguration config, int player)
        {
            int score = 0;
            ECellState playerCell = player == 1 ? ECellState.Player1 : ECellState.Player2;
            ECellState opponentCell = player == 1 ? ECellState.Player2 : ECellState.Player1;

            for (int x = 0; x < config.BoardWidth; x++)
            {
                for (int y = 0; y < config.BoardHeight; y++)
                {
                    if (board[x, y] == ECellState.Empty) continue;

                    foreach (var (dx, dy) in Directions)
                    {
                        var line = GetLine(board, config, x, y, dx, dy, config.WinCondition);
                        if (line.Count == config.WinCondition)
                            score += EvaluateLine(line, playerCell, opponentCell);
                    }
                }
            }

            return score;
        }

        private int EvaluateLine(List<ECellState> line, ECellState playerCell, ECellState opponentCell)
        {
            int playerCount = line.Count(c => c == playerCell);
            int opponentCount = line.Count(c => c == opponentCell);

            if (playerCount > 0 && opponentCount == 0) return (int)Math.Pow(10, playerCount);
            if (opponentCount > 0 && playerCount == 0) return -(int)Math.Pow(10, opponentCount);
            return 0;
        }

        private List<int> GetValidMovesNearPieces(ECellState[,] board, GameConfiguration config)
        {
            var moves = new HashSet<int>();
            for (int x = 0; x < config.BoardWidth; x++)
            {
                for (int y = 0; y < config.BoardHeight; y++)
                {
                    if (board[x, y] != ECellState.Empty)
                    {
                        for (int dx = -1; dx <= 1; dx++)
                        {
                            int nx = x + dx;

                            if (config.IsCylindrical)
                                nx = (nx + config.BoardWidth) % config.BoardWidth;

                            if (nx >= 0 && nx < config.BoardWidth && board[nx,0] == ECellState.Empty)
                                moves.Add(nx);
                        }
                    }
                }
            }
            if (moves.Count == 0) return GetValidMoves(board, config);
            return moves.ToList();
        }

        private List<int> GetValidMoves(ECellState[,] board, GameConfiguration config)
        {
            var moves = new List<int>();
            for (int x = 0; x < config.BoardWidth; x++)
                if (board[x, 0] == ECellState.Empty)
                    moves.Add(x);
            return moves;
        }

        private ECellState[,] MakeMove(ECellState[,] board, GameConfiguration config, int column, int player)
        {
            var newBoard = (ECellState[,])board.Clone();
            ECellState cell = player == 1 ? ECellState.Player1 : ECellState.Player2;
            for (int y = config.BoardHeight - 1; y >= 0; y--)
            {
                if (newBoard[column, y] == ECellState.Empty)
                {
                    newBoard[column, y] = cell;
                    break;
                }
            }
            return newBoard;
        }

        private List<ECellState> GetLine(ECellState[,] board, GameConfiguration config, int x, int y, int dx, int dy, int length)
        {
            var line = new List<ECellState>();

            for (int i = 0; i < length; i++)
            {
                int nx = x + i * dx;
                int ny = y + i * dy;

                // Horizontal wrap if cylindrical
                if (config.IsCylindrical)
                    nx = (nx + config.BoardWidth) % config.BoardWidth;

                // Vertical wrapping is NOT used for gravity games
                if (ny < 0 || ny >= config.BoardHeight)
                    break;

                // Horizontal bounds only matter if NOT cylindrical
                if (!config.IsCylindrical && (nx < 0 || nx >= config.BoardWidth))
                    break;

                line.Add(board[nx, ny]);
            }

            return line.Count == length ? line : new List<ECellState>();
        }

        private bool IsBoardFull(ECellState[,] board, GameConfiguration config)
        {
            for (int x = 0; x < config.BoardWidth; x++)
                if (board[x, 0] == ECellState.Empty) return false;
            return true;
        }

        private int GetOpponent(int player) => player == 1 ? 2 : 1;

        private ECellState CheckWinner(ECellState[,] board, GameConfiguration config)
        {
            for (int x = 0; x < config.BoardWidth; x++)
            {
                for (int y = 0; y < config.BoardHeight; y++)
                {
                    var cell = board[x, y];
                    if (cell == ECellState.Empty) continue;
                    foreach (var (dx, dy) in Directions)
                    {
                        var line = GetLine(board, config, x, y, dx, dy, config.WinCondition);
                        if (line.Count == config.WinCondition && line.All(c => c == cell))
                            return cell == ECellState.Player1 ? ECellState.Player1Wins : ECellState.Player2Wins;
                    }
                }
            }
            return ECellState.Empty;
        }
    }
}
