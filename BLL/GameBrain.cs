namespace BLL;

public class GameBrain
{
    private ECellState[,] GameBoard { get; set; }

    public GameConfiguration Config { get; }
    private string Player1Name { get; }
    private string Player2Name { get; }

    private bool NextMoveByP1 { get; set; } = true;

    public GameBrain(GameConfiguration config, string player1Name, string player2Name)
    {
        Config = config;
        Player1Name = player1Name;
        Player2Name = player2Name;
        GameBoard = new ECellState[config.BoardWidth, config.BoardHeight];
    }

    public ECellState[,] GetBoard()
    {
        var gameBoardCopy = new ECellState[Config.BoardWidth, Config.BoardHeight];
        Array.Copy(GameBoard, gameBoardCopy, GameBoard.Length);
        return gameBoardCopy;
    }

    public string GetCurrentPlayerName() => NextMoveByP1 ? Player1Name : Player2Name;
    
    public string GetNextPlayerName() => !NextMoveByP1 ? Player1Name : Player2Name;
    public bool IsNextPlayer1() => NextMoveByP1;
    public ECellState GetCurrentPlayerCell() => NextMoveByP1 ? ECellState.Player1 : ECellState.Player2;

    public bool CanMakeMove(int column)
    {
        if (column < 0 || column >= Config.BoardWidth) return false;
        return true;
    }
    
    public int GetNextEmptyRow(int column)
    {
        for (int row = Config.BoardHeight - 1; row >= 0; row--)
        {
            if (GameBoard[column, row] == ECellState.Empty)
                return row;
        }
        return -1; //if full
    }
    
    public void CommitMove(int column, int row, ECellState player)
    {
        if (row >= 0 && row < Config.BoardHeight && column >= 0 && column < Config.BoardWidth)
        {
            GameBoard[column, row] = player;
            NextMoveByP1 = !NextMoveByP1; 
        }
    }
    
    public bool IsBoardFull()
    {
        for (int x = 0; x < Config.BoardWidth; x++)
        {
            if (GameBoard[x, 0] == ECellState.Empty) return false; // top row still empty
        }
        return true;
    }
    
    public ECellState CheckWinner(int lastX, int lastY)
    {
        var player = GameBoard[lastX, lastY];
        if (player == ECellState.Empty) return ECellState.Empty;
        
        var directions = new (int dx, int dy)[]
        {
            (1, 0),  // horizontal
            (0, 1),  // vertical
            (1, 1),  // diagonal down-right
            (1, -1)  // diagonal up-right
        };

        foreach (var (dx, dy) in directions)
        {
            var tempCells = new HashSet<(int x, int y)> { (lastX, lastY) }; // always include the last move

            // forward
            tempCells.UnionWith(GetCellsInDirection(lastX, lastY, dx, dy, player));

            // backward
            tempCells.UnionWith(GetCellsInDirection(lastX, lastY, -dx, -dy, player));

            if (tempCells.Count >= Config.WinCondition)
            {
                foreach (var (x, y) in tempCells)
                    GameBoard[x, y] = player == ECellState.Player1
                        ? ECellState.Player1Wins
                        : ECellState.Player2Wins;

                return player == ECellState.Player1
                    ? ECellState.Player1Wins
                    : ECellState.Player2Wins;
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
        while (steps < Config.BoardWidth) // only traverse one full wrap max
        {
            if (Config.IsCylindrical)
            {
                if (x < 0) x = Config.BoardWidth - 1;
                if (x >= Config.BoardWidth) x = 0;
            }
            else if (x < 0 || x >= Config.BoardWidth)
            {
                break;
            }

            if (y < 0 || y >= Config.BoardHeight || GameBoard[x, y] != player)
                break;

            cells.Add((x, y));
            
            x += dx;
            y += dy;
            steps++;
        }

        return cells;
    }

}