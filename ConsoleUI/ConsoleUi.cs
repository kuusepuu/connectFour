using BLL;
using System;
using System.Threading;

namespace ConsoleUI
{
    public static class Ui
    {
        public static void DrawBoard(ECellState[,] gameBoard, GameConfiguration config, int selectedColumn = -1, bool isPlayer1 = true)
        {
            int width = gameBoard.GetLength(0);
            int height = gameBoard.GetLength(1);

            var playerColor = isPlayer1
                ? ColorMapper.ToConsoleColor(config.Player1Color)
                : ColorMapper.ToConsoleColor(config.Player2Color);

            // Top row: arrows
            Console.Write("     ");
            for (int x = 0; x < width; x++)
            {
                if (x == selectedColumn)
                {
                    Console.ForegroundColor = playerColor;
                    Console.Write("↓");
                    Console.ResetColor();
                }
                else
                {
                    Console.Write("↓");
                    Console.ResetColor();
                }
                Console.Write("   ");
            }
            Console.WriteLine();

            // Board cells
            for (int y = 0; y < height; y++)
            {
                Console.Write("   ");
                for (int x = 0; x < width; x++)
                    Console.Write("+---");
                Console.WriteLine("+");

                Console.Write("   ");
                for (int x = 0; x < width; x++)
                {
                    if (config.IsCylindrical && x == 0)
                        Console.Write(" ");
                    else
                        Console.Write("|");

                    PrintCell(gameBoard[x, y], config);
                }
                Console.WriteLine(config.IsCylindrical ? " " : "|");
            }

            // Bottom border
            Console.Write("   ");
            for (int x = 0; x < width; x++)
                Console.Write("+---");
            Console.WriteLine("+");
        }

        private static void PrintCell(ECellState cellValue, GameConfiguration config)
        {
            switch (cellValue)
            {
                case ECellState.Empty:
                    Console.Write("   ");
                    break;
                case ECellState.Player1:
                    Console.ForegroundColor = ColorMapper.ToConsoleColor(config.Player1Color);;
                    Console.Write(" O ");
                    Console.ResetColor();
                    break;
                case ECellState.Player2:
                    Console.ForegroundColor = ColorMapper.ToConsoleColor(config.Player2Color);;
                    Console.Write(" O ");
                    Console.ResetColor();
                    break;
                case ECellState.Player1Wins:
                    Console.ForegroundColor = ColorMapper.ToConsoleColor(config.Player1Color);;
                    Console.Write(" W ");
                    Console.ResetColor();
                    break;
                case ECellState.Player2Wins:
                    Console.ForegroundColor = ColorMapper.ToConsoleColor(config.Player2Color);;
                    Console.Write(" W ");
                    Console.ResetColor();
                    break;
                default:
                    Console.Write(" ? ");
                    break;
            }
        }

        public static void ShowCurrentPlayer(string playerName, GameConfiguration config, bool isPlayer1)
        {
            var originalColor = Console.ForegroundColor;
            var color = isPlayer1
                ? ColorMapper.ToConsoleColor(config.Player1Color)
                : ColorMapper.ToConsoleColor(config.Player2Color);;

            Console.ForegroundColor = color;
            Console.WriteLine($"It's {playerName}'s turn!");
            Console.ForegroundColor = originalColor;
        }

        public static void ShowWinner(string winnerName, GameConfiguration config, bool isPlayer1)
        {
            var originalColor = Console.ForegroundColor;
            var color = isPlayer1
                ? ColorMapper.ToConsoleColor(config.Player2Color)
                : ColorMapper.ToConsoleColor(config.Player1Color);;

            Console.ForegroundColor = color;
            Console.WriteLine($"{winnerName} WINS!");
            Console.ForegroundColor = originalColor;
        }

        public static void DropPieceAnimation(GameBrain gameBrain, GameConfiguration config, int column, ECellState player)
        {
            var board = gameBrain.GetBoard();
            int targetRow = gameBrain.GetNextEmptyRow(column);

            if (targetRow == -1) return;

            var tempBoard = (ECellState[,])board.Clone();

            for (int y = 0; y <= targetRow; y++)
            {
                tempBoard[column, y] = player;
                if (y > 0) tempBoard[column, y - 1] = ECellState.Empty;

                Console.Clear();
                DrawBoard(tempBoard, config);
                Thread.Sleep(80);
            }
        }
    }
}
