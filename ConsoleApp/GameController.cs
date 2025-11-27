using BLL;
using ConsoleUI;
using DataAccessLayer;
using Microsoft.EntityFrameworkCore; 

namespace ConsoleApp
{
    public class GameController
    {

        private GameBrain Brain { get; }
        private readonly IRepository<GameSession> _sessionRepo; 

        public GameController(GameSession session, IRepository<GameSession> sessionRepo)
        {
            Brain = new GameBrain(session);
            _sessionRepo = sessionRepo; // DB-backed repo 
        }

        public void GameLoop()
        {
            bool gameOver = false;
            int selectedColumn = 0;
            var config = Brain.GetConfig(); // Get configuration once

            do
            {
                _sessionRepo.Save(Brain.GetSession());
                Console.Clear();
                Ui.DrawBoard(Brain.GetBoard(), config);
                Ui.ShowCurrentPlayer(Brain.GetCurrentPlayerName(), config, Brain.IsNextPlayer1());

                // --- COLUMN SELECTION ---
                bool columnChosen = false;
                while (!columnChosen)
                {
                    Console.Clear();
                    Ui.DrawBoard(Brain.GetBoard(), config, selectedColumn, Brain.IsNextPlayer1());
                    Ui.ShowCurrentPlayer(Brain.GetCurrentPlayerName(), config, Brain.IsNextPlayer1());
                    Console.WriteLine("Game is saved and updated automatically!");
                    Console.WriteLine("Move with arrows, Enter to drop, X to exit, S to save as new");

                    var key = Console.ReadKey(true).Key;
                    switch (key)
                    {
                        case ConsoleKey.LeftArrow:
                            selectedColumn = selectedColumn == 0 ? Brain.GetBoard().GetLength(0) - 1 : selectedColumn - 1;
                            break;
                        case ConsoleKey.RightArrow:
                            selectedColumn = selectedColumn == Brain.GetBoard().GetLength(0) - 1 ? 0 : selectedColumn + 1;
                            break;
                        case ConsoleKey.Enter:
                            columnChosen = true;
                            break;
                        case ConsoleKey.S: // "Save New"
                            string? newName;
                            do
                            {
                                Console.Write("Enter a name for the new save: ");
                                newName = Console.ReadLine()?.Trim();
                            } while (string.IsNullOrWhiteSpace(newName));

                            var originalName = Brain.GetSession().Name;
                            
                            Brain.GetSession().Name = $"{newName}_{Brain.GetSession().Name}";

                            // Create the new snapshot
                            _sessionRepo.SaveNew(Brain.GetSession());
                            Brain.GetSession().Name = originalName;
                            Console.WriteLine("Game saved as new!");
                            Console.ReadKey(true);
                            break;

                        case ConsoleKey.X:
                            _sessionRepo.Save(Brain.GetSession());
                            columnChosen = true;
                            gameOver = true;
                            break;
                    }
                }

                if (gameOver) break;

                int targetRow = Brain.GetNextEmptyRow(selectedColumn);
                if (targetRow == -1)
                {
                    Console.WriteLine("❌ Column is full!");
                    Console.ReadKey();
                    continue;
                }

                Ui.DropPieceAnimation(Brain, config, selectedColumn, Brain.GetCurrentPlayerCell());
                Brain.CommitMove(selectedColumn, targetRow);
                
                Brain.CheckWinner(selectedColumn, targetRow);

                if (Brain.IsFinished())
                {
                    Console.Clear();
                    Ui.DrawBoard(Brain.GetBoard(), config);
                    Ui.ShowWinner(Brain.GetWinner() == 1 ? "Player 1" : "Player 2", config, Brain.IsNextPlayer1());
                    gameOver = true;
                    continue;
                }

                if (Brain.IsBoardFull())
                {
                    Console.Clear();
                    Ui.DrawBoard(Brain.GetBoard(), config);
                    Console.WriteLine("It's a draw!");
                    _sessionRepo.Save(Brain.GetSession());
                    gameOver = true;
                }

            } while (!gameOver);

            Console.WriteLine("Game over. Press any key to return...");
            Console.ReadKey();
        }
    }
}

