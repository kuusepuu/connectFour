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
        Console.CursorVisible = false;
        bool gameOver = false;

        do
        {
            Console.Clear();
            Ui.DrawBoard(GameBrain.GetBoard());
            Ui.ShowCurrentPlayer(GameBrain.GetCurrentPlayerName(), GameBrain.IsNextPlayer1());

            int selectedColumn = 0;
            bool columnChosen = false;

            while (!columnChosen)
            {
                Console.Clear();
                Ui.DrawBoard(GameBrain.GetBoard(), selectedColumn, GameBrain.IsNextPlayer1());
                Ui.ShowCurrentPlayer(GameBrain.GetCurrentPlayerName(), GameBrain.IsNextPlayer1());
                Console.WriteLine("Move with left and right arrow keys, drop piece with enter, press X to exit");

                var key = Console.ReadKey(true).Key;

                switch (key)
                {
                    case ConsoleKey.LeftArrow:
                        selectedColumn = selectedColumn == 0 ? GameBrain.Config.BoardWidth - 1 : selectedColumn - 1;
                        break;

                    case ConsoleKey.RightArrow:
                        selectedColumn = selectedColumn == GameBrain.Config.BoardWidth - 1 ? 0 : selectedColumn + 1;
                        break;

                    case ConsoleKey.Enter:
                        columnChosen = true;
                        break;

                    case ConsoleKey.X:
                        gameOver = true;
                        columnChosen = true;
                        break;
                }
            }

            if (gameOver) break;

            // Capture the current player before making the move
            var droppingPlayer = GameBrain.GetCurrentPlayerCell();

            // Get the target row
            int targetRow = GameBrain.GetNextEmptyRow(selectedColumn);
            if (targetRow == -1)
            {
                Console.WriteLine("❌ Column is full!");
                Console.ReadKey();
                continue;
            }

            Ui.DropPieceAnimation(GameBrain, selectedColumn, droppingPlayer);
            GameBrain.CommitMove(selectedColumn, targetRow, droppingPlayer);

            var winner = GameBrain.CheckWinner(selectedColumn, targetRow);
            if (winner != ECellState.Empty)
            {
                Console.Clear();
                Ui.DrawBoard(GameBrain.GetBoard());
                Ui.ShowWinner(GameBrain.GetNextPlayerName(), !GameBrain.IsNextPlayer1());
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