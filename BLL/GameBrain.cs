

namespace BLL
{
    public class GameBrain
    {
        private GameSession Session { get; }

        public GameBrain(GameSession session)
        {
            Session = session;
        }

        // --- GETTER METHODS FOR UI/CONTROLLER ---
        public ECellState[,] GetBoard()
        {
            var copy = new ECellState[Session.Config.BoardWidth, Session.Config.BoardHeight];
            Array.Copy(Session.Board, copy, Session.Board.Length);
            return copy;
        }

        public GameConfiguration GetConfig() => Session.Config;
        public GameSession GetSession() => Session;

        public string GetCurrentPlayerName() => Session.CurrentPlayer == 1 ? "Player 1" : "Player 2";

        public string GetNextPlayerName() => Session.CurrentPlayer == 1 ? "Player 2" : "Player 1";

        public bool IsNextPlayer1() => Session.CurrentPlayer == 1;

        public ECellState GetCurrentPlayerCell() => Session.CurrentPlayer == 1 ? ECellState.Player1 : ECellState.Player2;

        public int GetCurrentPlayer => Session.CurrentPlayer;

        public int GetMoveCount() => Session.MoveCount;

        public bool IsFinished() => Session.IsFinished;

        public int? GetWinner() => Session.Winner;
        

        // --- GAME LOGIC METHODS ---
        public int GetNextEmptyRow(int column)
        {
            for (int row = Session.Config.BoardHeight - 1; row >= 0; row--)
            {
                if (Session.Board[column, row] == ECellState.Empty)
                    return row;
            }
            return -1;
        }

        public void CommitMove(int column, int row)
        {
            var playerCell = GetCurrentPlayerCell();
            if (row >= 0 && row < Session.Config.BoardHeight && column >= 0 && column < Session.Config.BoardWidth)
            {
                Session.Board[column, row] = playerCell;
                Session.CurrentPlayer = Session.CurrentPlayer == 1 ? 2 : 1;
                Session.MoveCount++;
            }
        }

        public bool IsBoardFull()
        {
            for (int x = 0; x < Session.Config.BoardWidth; x++)
                if (Session.Board[x, 0] == ECellState.Empty)
                    return false;
            return true;
        }

        public ECellState CheckWinner(int lastX, int lastY)
        {
            var player = Session.Board[lastX, lastY];
            if (player == ECellState.Empty) return ECellState.Empty;

            var directions = new (int dx, int dy)[] { (1, 0), (0, 1), (1, 1), (1, -1) };

            foreach (var (dx, dy) in directions)
            {
                var tempCells = new HashSet<(int x, int y)> { (lastX, lastY) };
                tempCells.UnionWith(GetCellsInDirection(lastX, lastY, dx, dy, player));
                tempCells.UnionWith(GetCellsInDirection(lastX, lastY, -dx, -dy, player));

                if (tempCells.Count >= Session.Config.WinCondition)
                {
                    foreach (var (x, y) in tempCells)
                        Session.Board[x, y] = player == ECellState.Player1 ? ECellState.Player1Wins : ECellState.Player2Wins;

                    Session.Winner = player == ECellState.Player1 ? 1 : 2;
                    Session.IsFinished = true;
                    return player == ECellState.Player1 ? ECellState.Player1Wins : ECellState.Player2Wins;
                }
            }
            return ECellState.Empty;
        }

        private HashSet<(int x, int y)> GetCellsInDirection(int startX, int startY, int dx, int dy, ECellState player)
        {
            var cells = new HashSet<(int x, int y)>();
            int x = startX + dx;
            int y = startY + dy;
            int steps = 0;

            while (steps < Session.Config.BoardWidth)
            {
                if (Session.Config.IsCylindrical)
                {
                    if (x < 0) x = Session.Config.BoardWidth - 1;
                    if (x >= Session.Config.BoardWidth) x = 0;
                }
                else if (x < 0 || x >= Session.Config.BoardWidth)
                    break;

                if (y < 0 || y >= Session.Config.BoardHeight || Session.Board[x, y] != player)
                    break;

                cells.Add((x, y));
                x += dx;
                y += dy;
                steps++;
            }

            return cells;
        }
    }
}
