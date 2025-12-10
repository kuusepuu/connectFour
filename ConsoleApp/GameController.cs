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
        private readonly AiLogic _aiLogic = new AiLogic();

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

                // Check if current player is AI
                bool isCurrentPlayerAI = (Brain.IsNextPlayer1() && config.P1Type != EPlayerType.Human) ||
                                         (!Brain.IsNextPlayer1() && config.P2Type != EPlayerType.Human);

                if (isCurrentPlayerAI)
                {
                    // AI's turn
                    Console.WriteLine("AI is thinking...");
                    var board = Brain.GetBoard();
                    int currentPlayer = Brain.IsNextPlayer1() ? 1 : 2;
                    
                    // Determine AI depth based on which player is currently AI
                    int aiDepth = Brain.IsNextPlayer1() ?
                                  (config.P1Type == EPlayerType.AiEasy ? 3 :
                                   config.P1Type == EPlayerType.AiNormal ? 5 : 7) :
                                  (config.P2Type == EPlayerType.AiEasy ? 3 :
                                   config.P2Type == EPlayerType.AiNormal ? 5 : 7);
                    
                    // Get AI's best move
                    int aiColumn = _aiLogic.GetBestMove(board, config, currentPlayer, aiDepth);
                    int targetRow = Brain.GetNextEmptyRow(aiColumn);
                    
                    if (targetRow != -1)
                    {
                        // Show AI's move with animation
                        Ui.DropPieceAnimation(Brain, config, aiColumn, Brain.GetCurrentPlayerCell());
                        Brain.CommitMove(aiColumn, targetRow);
                        Brain.CheckWinner(aiColumn, targetRow);
                        
                        // Check for game end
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
                            continue;
                        }
                    }
                    else
                    {
                        // This shouldn't happen, but just in case
                        Console.WriteLine("AI made an invalid move!");
                        continue;
                    }
                }
                else
                {
                    // Human player's turn - existing logic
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
                                
                                // Create the new snapshot
                                _sessionRepo.SaveNew(Brain.GetSession(), newName);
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
                }

            } while (!gameOver);

            Console.WriteLine("Game over. Press any key to return...");
            Console.ReadKey();
        }
    }
}

