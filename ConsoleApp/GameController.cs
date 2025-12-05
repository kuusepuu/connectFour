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
            var sessionRepo = new SessionRepositoryJson();
            bool gameOver = false;
            int selectedColumn = 0;
            var config = Brain.GetConfig(); // Get configuration once

            do
            {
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
                    Console.WriteLine("Move with arrows, Enter to drop, X to exit, S to save as new, U to save/update");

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
                        case ConsoleKey.U:
                            var session = Brain.GetSession();
                            if (string.IsNullOrEmpty(session.SourceFileName)) //TODO: figure out how to track db
                            {
                                // First save — ask user for name
                                string? inputName;
                                do
                                {
                                    Console.Write("Enter a name for your game: ");
                                    inputName = Console.ReadLine()?.Trim();
                                } while (string.IsNullOrWhiteSpace(inputName));

                                // Sanitize input
                                Brain.GetSession().Name = string.Concat(inputName.Split(Path.GetInvalidFileNameChars()));
                            }

                            _sessionRepo.Save(session);
                            Console.WriteLine("Game saved!");
                            Console.ReadKey(true);
                            break;
                        case ConsoleKey.S: // "Save New"
                            string? newName;
                            do
                            {
                                Console.Write("Enter a name for the new save: ");
                                newName = Console.ReadLine()?.Trim();
                            } while (string.IsNullOrWhiteSpace(newName));

                            Brain.GetSession().Name = string.Concat(newName.Split(Path.GetInvalidFileNameChars()));

                            // Use SaveNew to create a new file/ID
                            _sessionRepo.SaveNew(Brain.GetSession());
                            Console.WriteLine("Game saved as new!");
                            Console.ReadKey(true);
                            break;
                        case ConsoleKey.X:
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
                    gameOver = true;
                }

            } while (!gameOver);

            Console.WriteLine("Game over. Press any key to return...");
            Console.ReadKey();
        }
    }
}

