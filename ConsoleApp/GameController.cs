using BLL;
using ConsoleUI;

namespace ConsoleApp;

public class GameController
{
    private GameBrain GameBrain { get; set; }

    public GameController(GameConfiguration config)
    {
        GameBrain = new GameBrain(config, "Player 1", "Player 2");
    }

    public void GameLoop()
    {
        var gameOver = false;

        do
        {
            Console.Clear();
            
            Ui.DrawBoard(GameBrain.GetBoard());
            
            Ui.ShowCurrentPlayer(GameBrain.GetCurrentPlayerName(), GameBrain.IsNextPlayer1());
            
            Console.Write("Choose column (1 - {0}, or X to exit): ", GameBrain.Config.BoardWidth);
            var input = Console.ReadLine();
            if (input?.ToLower() == "x")
            {
                gameOver = true;
                continue;
            }
            
            if (!int.TryParse(input, out int column))
            {
                Console.WriteLine("❌ Invalid input. Please enter a number.");
                Console.ReadKey();
                continue;
            }

            column -= 1;
            
            if (!GameBrain.CanMakeMove(column))
            {
                Console.WriteLine($"❌ Invalid column. Please enter between 1 and {GameBrain.Config.BoardWidth}.");
                Console.ReadKey();
                continue;
            }
            
            // Capture the current player before making the move
            var droppingPlayer = GameBrain.GetCurrentPlayerCell();

            // Get the target row
            int targetRow = GameBrain.GetNextEmptyRow(column);
            if (targetRow == -1)
            {
                Console.WriteLine("❌ Column is full!");
                Console.ReadKey();
                continue;
            }
            
            Ui.DropPieceAnimation(GameBrain, column, droppingPlayer);
            
            GameBrain.CommitMove(column, targetRow, droppingPlayer);

            var winner = GameBrain.CheckWinner(column, targetRow);
            if (winner != ECellState.Empty)
            {
                Console.Clear();
                Ui.DrawBoard(GameBrain.GetBoard());
                Console.WriteLine($"{GameBrain.GetCurrentPlayerName()} WINS!");
                gameOver = true;
                continue;
            }
            
            if (GameBrain.IsBoardFull())
            {
                Console.Clear();
                Ui.DrawBoard(GameBrain.GetBoard());
                Console.WriteLine("It's a draw!");
                gameOver = true;
            }

        } while (!gameOver);

        Console.WriteLine("Game over. Press any key to return...");
        Console.ReadKey();
    }
    
}