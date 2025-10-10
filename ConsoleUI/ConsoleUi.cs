using BLL;
using MenuSystem;

namespace ConsoleUI;

public static class Ui
{
    public static void DrawBoard(ECellState[,] gameBoard)
    {
        int width = gameBoard.GetLength(0);
        int height = gameBoard.GetLength(1);

        // Column numbers
        Console.Write("   ");
        for (int x = 0; x < width; x++)
        {
            Console.Write($" {x + 1,2} ");
        }
        Console.WriteLine();

        for (int y = 0; y < height; y++)
        {
            Console.Write("   ");
            for (int x = 0; x < width; x++)
            {
                Console.Write("+---");
            }
            Console.WriteLine("+");

            Console.Write("   ");
            for (int x = 0; x < width; x++)
            {
                Console.Write("|");
                PrintCell(gameBoard[x, y]);
            }
            Console.WriteLine("|");
        }

        // Bottom border
        Console.Write("   ");
        for (int x = 0; x < width; x++)
        {
            Console.Write("+---");
        }
        Console.WriteLine("+");
    }

    private static void PrintCell(ECellState cellValue)
    {
        switch (cellValue)
        {
            case ECellState.Empty:
                Console.Write("   ");
                break;
            case ECellState.Player1:
                Console.ForegroundColor = MenuState.CurrentConfig.Player1Color;
                Console.Write(" O ");
                Console.ResetColor();
                break;
            case ECellState.Player2:
                Console.ForegroundColor = MenuState.CurrentConfig.Player2Color;
                Console.Write(" O ");
                Console.ResetColor();
                break;
            case ECellState.Player1Wins:
                Console.ForegroundColor = MenuState.CurrentConfig.Player1Color;
                Console.Write(" W ");
                Console.ResetColor();
                break;
            case ECellState.Player2Wins:
                Console.ForegroundColor = MenuState.CurrentConfig.Player2Color;
                Console.Write(" W ");
                Console.ResetColor();
                break;
            default:
                Console.Write(" ? ");
                break;
        }
    }

    public static void ShowCurrentPlayer(string playerName, bool isPlayer1)
    {
        var originalColor = Console.ForegroundColor;
        var color = isPlayer1
            ? MenuState.CurrentConfig.Player1Color
            : MenuState.CurrentConfig.Player2Color;

        Console.ForegroundColor = color;
        Console.WriteLine($"It's {playerName}'s turn!");
        Console.ForegroundColor = originalColor;
    }

    public static void ShowWinner(string winnerName, bool isPlayer1)
    {
        var originalColor = Console.ForegroundColor;
        var color = isPlayer1
            ? MenuState.CurrentConfig.Player1Color
            : MenuState.CurrentConfig.Player2Color;

        Console.ForegroundColor = color;
        Console.WriteLine($"{winnerName} WINS!");
        Console.ForegroundColor = originalColor;
    }
    
    public static void DropPieceAnimation(GameBrain gameBrain, int column, ECellState player)
    {
        var board = gameBrain.GetBoard();
        int targetRow = gameBrain.GetNextEmptyRow(column);

        if (targetRow == -1) return; // Column full, nothing to animate

        var tempBoard = (ECellState[,])board.Clone();

        for (int y = 0; y <= targetRow; y++)
        {
            tempBoard[column, y] = player;
            if (y > 0) tempBoard[column, y - 1] = ECellState.Empty;

            Console.Clear();
            DrawBoard(tempBoard);
            Thread.Sleep(80); // drop speed
        }
    }


}