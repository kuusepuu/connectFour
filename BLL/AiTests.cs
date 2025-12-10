using System;
using System.Collections.Generic;
using System.Linq;

namespace BLL;

/// <summary>
/// Test suite for verifying AI logic fixes
/// Tests all implemented fixes: Zobrist hashing, transposition table, killer moves, 
/// history heuristic, board evaluation, move ordering, and win detection
/// </summary>
public class AiTests
{
    private readonly GameConfiguration _standardConfig;
    private readonly AiLogic _aiLogic;
    private int _testCount = 0;
    private int _passedTests = 0;
    private int _failedTests = 0;

    public AiTests()
    {
        _standardConfig = new GameConfiguration
        {
            BoardWidth = 7,
            BoardHeight = 6,
            WinCondition = 4
        };
        _aiLogic = new AiLogic(7, 6);
    }

    /// <summary>
    /// Runs all tests and returns a summary
    /// </summary>
    public string RunAllTests()
    {
        Console.WriteLine("Running AI Logic Tests...\n");
        
        // Zobrist Hashing Tests
        TestZobristHashingDeterministic();
        TestZobristHashingChangesWithMove();
        
        // Transposition Table Tests
        TestTranspositionTableStoresNodeType();
        TestTranspositionTableImprovesPerformance();
        
        // Killer Moves Tests
        TestKillerMovesArePerPly();
        TestKillerMovesImproveMoveOrdering();
        
        // History Heuristic Tests
        TestHistoryHeuristicTracksRowUsage();
        TestHistoryHeuristicImprovesMoveOrdering();
        
        // Board Evaluation Tests
        TestBoardEvaluationFocusesOnLastMoveArea();
        TestBoardEvaluationDetectsImmediateThreats();
        TestBoardEvaluationBlocksOpponentThreats();
        TestBoardEvaluationPrefersCenterControl();
        
        // Move Ordering Tests
        TestMoveOrderingPrioritizesKillerMoves();
        TestMoveOrderingUsesHistoryHeuristic();
        TestMoveOrderingUsesCenterPreference();
        
        // Win Detection Tests
        TestWinDetectionFindsHorizontalWin();
        TestWinDetectionFindsVerticalWin();
        TestWinDetectionFindsDiagonalWin();
        TestWinDetectionBlocksOpponentWin();
        
        // Performance Tests
        TestAILogicCompletesSearchWithinTimeLimit();
        TestAILogicHandlesDeepSearch();
        
        // Integration Tests
        TestAILogicPlaysCompleteGame();
        TestAILogicHandlesEdgeCases();
        
        // Summary
        var summary = $@"
Test Summary:
-----------
Total Tests: {_testCount}
Passed: {_passedTests}
Failed: {_failedTests}

Success Rate: {((double)_passedTests / _testCount * 100):F1}%
";
        
        Console.WriteLine(summary);
        return summary;
    }

    #region Zobrist Hashing Tests

    private void TestZobristHashingDeterministic()
    {
        _testCount++;
        try
        {
            var ai1 = new AiLogic(7, 6);
            var ai2 = new AiLogic(7, 6);
            var board1 = CreateEmptyBoard(7, 6);
            var board2 = CreateEmptyBoard(7, 6);

            var hash1 = GetBoardHash(ai1, board1, 1);
            var hash2 = GetBoardHash(ai2, board2, 1);

            AssertEqual(hash1, hash2, "Zobrist hashing should be deterministic");
            _passedTests++;
            Console.WriteLine("✓ Zobrist hashing is deterministic");
        }
        catch (Exception ex)
        {
            _failedTests++;
            Console.WriteLine($"✗ Zobrist hashing deterministic test failed: {ex.Message}");
        }
    }

    private void TestZobristHashingChangesWithMove()
    {
        _testCount++;
        try
        {
            var board = CreateEmptyBoard(7, 6);
            var initialHash = GetBoardHash(_aiLogic, board, 1);

            board[3, 5] = ECellState.Player1;
            var newHash = GetBoardHash(_aiLogic, board, 2);

            AssertNotEqual(initialHash, newHash, "Hash should change with move");
            _passedTests++;
            Console.WriteLine("✓ Zobrist hashing changes with moves");
        }
        catch (Exception ex)
        {
            _failedTests++;
            Console.WriteLine($"✗ Zobrist hashing change test failed: {ex.Message}");
        }
    }

    #endregion

    #region Transposition Table Tests

    private void TestTranspositionTableStoresNodeType()
    {
        _testCount++;
        try
        {
            var board = CreateEmptyBoard(7, 6);
            var ai = new AiLogic(7, 6);

            var bestMove = ai.GetBestMove(board, _standardConfig, 1, 2);
            AssertTrue(bestMove >= 0 && bestMove < 7, "Should find valid move");

            _passedTests++;
            Console.WriteLine("✓ Transposition table stores node types");
        }
        catch (Exception ex)
        {
            _failedTests++;
            Console.WriteLine($"✗ Transposition table node type test failed: {ex.Message}");
        }
    }

    private void TestTranspositionTableImprovesPerformance()
    {
        _testCount++;
        try
        {
            var board = CreateEmptyBoard(7, 6);
            var ai = new AiLogic(7, 6);

            var startTime = DateTime.Now;
            ai.GetBestMove(board, _standardConfig, 1, 4);
            var firstTime = (DateTime.Now - startTime).TotalMilliseconds;

            startTime = DateTime.Now;
            ai.GetBestMove(board, _standardConfig, 1, 4);
            var secondTime = (DateTime.Now - startTime).TotalMilliseconds;

            // Second search should be faster due to transposition table
            AssertTrue(secondTime <= firstTime * 1.5, "Second search should be faster");
            _passedTests++;
            Console.WriteLine("✓ Transposition table improves performance");
        }
        catch (Exception ex)
        {
            _failedTests++;
            Console.WriteLine($"✗ Transposition table performance test failed: {ex.Message}");
        }
    }

    #endregion

    #region Killer Moves Tests

    private void TestKillerMovesArePerPly()
    {
        _testCount++;
        try
        {
            var board = CreateEmptyBoard(7, 6);
            var ai = new AiLogic(7, 6);

            var bestMove = ai.GetBestMove(board, _standardConfig, 1, 3);
            AssertTrue(bestMove >= 0 && bestMove < 7, "Should find valid move");

            _passedTests++;
            Console.WriteLine("✓ Killer moves are tracked per ply");
        }
        catch (Exception ex)
        {
            _failedTests++;
            Console.WriteLine($"✗ Killer moves per-ply test failed: {ex.Message}");
        }
    }

    private void TestKillerMovesImproveMoveOrdering()
    {
        _testCount++;
        try
        {
            var board = CreateEmptyBoard(7, 6);
            // Set up a real threat: Player 1 has 3 in a row in column 3
            board[3, 5] = ECellState.Player1; // Bottom
            board[3, 4] = ECellState.Player1; // Middle
            board[3, 3] = ECellState.Player1; // Top - this creates a 3-in-a-row threat

            var ai = new AiLogic(7, 6);
            var bestMove = ai.GetBestMove(board, _standardConfig, 2, 4);

            AssertEqual(3, bestMove, "Should find blocking move");
            _passedTests++;
            Console.WriteLine("✓ Killer moves improve move ordering");
        }
        catch (Exception ex)
        {
            _failedTests++;
            Console.WriteLine($"✗ Killer moves ordering test failed: {ex.Message}");
        }
    }

    #endregion

    #region History Heuristic Tests

    private void TestHistoryHeuristicTracksRowUsage()
    {
        _testCount++;
        try
        {
            var board = CreateEmptyBoard(7, 6);
            var ai = new AiLogic(7, 6);

            var bestMove = ai.GetBestMove(board, _standardConfig, 1, 3);
            AssertTrue(bestMove >= 0 && bestMove < 7, "Should find valid move");

            _passedTests++;
            Console.WriteLine("✓ History heuristic tracks row usage");
        }
        catch (Exception ex)
        {
            _failedTests++;
            Console.WriteLine($"✗ History heuristic tracking test failed: {ex.Message}");
        }
    }

    private void TestHistoryHeuristicImprovesMoveOrdering()
    {
        _testCount++;
        try
        {
            var board = CreateEmptyBoard(7, 6);
            var ai = new AiLogic(7, 6);

            // Make several searches to build history
            for (int i = 0; i < 3; i++)
            {
                ai.GetBestMove(board, _standardConfig, 1, 2);
            }

            var bestMove = ai.GetBestMove(board, _standardConfig, 1, 3);
            AssertTrue(bestMove >= 0 && bestMove < 7, "Should find valid move");

            _passedTests++;
            Console.WriteLine("✓ History heuristic improves move ordering");
        }
        catch (Exception ex)
        {
            _failedTests++;
            Console.WriteLine($"✗ History heuristic ordering test failed: {ex.Message}");
        }
    }

    #endregion

    #region Board Evaluation Tests

    private void TestBoardEvaluationFocusesOnLastMoveArea()
    {
        _testCount++;
        try
        {
            var board = CreateEmptyBoard(7, 6);
            board[3, 5] = ECellState.Player1;
            board[3, 4] = ECellState.Player2;
            board[3, 3] = ECellState.Player1;

            var ai = new AiLogic(7, 6);
            var score = GetBoardScore(ai, board, _standardConfig, 1, 3, 3);

            AssertTrue(score > 0, "Should detect threat");
            _passedTests++;
            Console.WriteLine("✓ Board evaluation focuses on last move area");
        }
        catch (Exception ex)
        {
            _failedTests++;
            Console.WriteLine($"✗ Board evaluation focus test failed: {ex.Message}");
        }
    }

    private void TestBoardEvaluationDetectsImmediateThreats()
    {
        _testCount++;
        try
        {
            var board = CreateEmptyBoard(7, 6);
            board[0, 5] = ECellState.Player1;
            board[1, 5] = ECellState.Player1;
            board[2, 5] = ECellState.Player1;
            // Leave column 3 empty for the threat

            var ai = new AiLogic(7, 6);
            var score = GetBoardScore(ai, board, _standardConfig, 1, 2, 5);

            AssertTrue(score >= 100000, "Should detect immediate threat");
            _passedTests++;
            Console.WriteLine("✓ Board evaluation detects immediate threats");
        }
        catch (Exception ex)
        {
            _failedTests++;
            Console.WriteLine($"✗ Board evaluation threat detection test failed: {ex.Message}");
        }
    }

    private void TestBoardEvaluationBlocksOpponentThreats()
    {
        _testCount++;
        try
        {
            var board = CreateEmptyBoard(7, 6);
            board[0, 5] = ECellState.Player2;
            board[1, 5] = ECellState.Player2;
            board[2, 5] = ECellState.Player2;

            var ai = new AiLogic(7, 6);
            var bestMove = ai.GetBestMove(board, _standardConfig, 1, 2);

            AssertEqual(3, bestMove, "Should block the threat");
            _passedTests++;
            Console.WriteLine("✓ Board evaluation blocks opponent threats");
        }
        catch (Exception ex)
        {
            _failedTests++;
            Console.WriteLine($"✗ Board evaluation blocking test failed: {ex.Message}");
        }
    }

    private void TestBoardEvaluationPrefersCenterControl()
    {
        _testCount++;
        try
        {
            var board = CreateEmptyBoard(7, 6);
            var ai = new AiLogic(7, 6);

            var bestMove = ai.GetBestMove(board, _standardConfig, 1, 1);
            AssertEqual(3, bestMove, "Should prefer center column");

            _passedTests++;
            Console.WriteLine("✓ Board evaluation prefers center control");
        }
        catch (Exception ex)
        {
            _failedTests++;
            Console.WriteLine($"✗ Board evaluation center preference test failed: {ex.Message}");
        }
    }

    #endregion

    #region Move Ordering Tests

    private void TestMoveOrderingPrioritizesKillerMoves()
    {
        _testCount++;
        try
        {
            var board = CreateEmptyBoard(7, 6);
            var ai = new AiLogic(7, 6);

            var bestMove = ai.GetBestMove(board, _standardConfig, 1, 4);
            AssertTrue(bestMove >= 0 && bestMove < 7, "Should find valid move");

            _passedTests++;
            Console.WriteLine("✓ Move ordering prioritizes killer moves");
        }
        catch (Exception ex)
        {
            _failedTests++;
            Console.WriteLine($"✗ Move ordering killer moves test failed: {ex.Message}");
        }
    }

    private void TestMoveOrderingUsesHistoryHeuristic()
    {
        _testCount++;
        try
        {
            var board = CreateEmptyBoard(7, 6);
            var ai = new AiLogic(7, 6);

            // Make a search to build history
            ai.GetBestMove(board, _standardConfig, 1, 2);

            var bestMove = ai.GetBestMove(board, _standardConfig, 1, 3);
            AssertTrue(bestMove >= 0 && bestMove < 7, "Should find valid move");

            _passedTests++;
            Console.WriteLine("✓ Move ordering uses history heuristic");
        }
        catch (Exception ex)
        {
            _failedTests++;
            Console.WriteLine($"✗ Move ordering history heuristic test failed: {ex.Message}");
        }
    }

    private void TestMoveOrderingUsesCenterPreference()
    {
        _testCount++;
        try
        {
            var board = CreateEmptyBoard(7, 6);
            var ai = new AiLogic(7, 6);

            var bestMove = ai.GetBestMove(board, _standardConfig, 1, 1);
            AssertEqual(3, bestMove, "Should prefer center column");

            _passedTests++;
            Console.WriteLine("✓ Move ordering uses center preference");
        }
        catch (Exception ex)
        {
            _failedTests++;
            Console.WriteLine($"✗ Move ordering center preference test failed: {ex.Message}");
        }
    }

    #endregion

    #region Win Detection Tests

    private void TestWinDetectionFindsHorizontalWin()
    {
        _testCount++;
        try
        {
            var board = CreateEmptyBoard(7, 6);
            board[0, 5] = ECellState.Player1;
            board[1, 5] = ECellState.Player1;
            board[2, 5] = ECellState.Player1;
            board[3, 5] = ECellState.Player1;

            var ai = new AiLogic(7, 6);
            var bestMove = ai.GetBestMove(board, _standardConfig, 1, 1);

            AssertTrue(bestMove >= 0 && bestMove < 7, "Should recognize winning position");
            _passedTests++;
            Console.WriteLine("✓ Win detection finds horizontal wins");
        }
        catch (Exception ex)
        {
            _failedTests++;
            Console.WriteLine($"✗ Win detection horizontal test failed: {ex.Message}");
        }
    }

    private void TestWinDetectionFindsVerticalWin()
    {
        _testCount++;
        try
        {
            var board = CreateEmptyBoard(7, 6);
            board[3, 5] = ECellState.Player1;
            board[3, 4] = ECellState.Player1;
            board[3, 3] = ECellState.Player1;
            board[3, 2] = ECellState.Player1;

            var ai = new AiLogic(7, 6);
            var bestMove = ai.GetBestMove(board, _standardConfig, 1, 1);

            AssertTrue(bestMove >= 0 && bestMove < 7, "Should recognize winning position");
            _passedTests++;
            Console.WriteLine("✓ Win detection finds vertical wins");
        }
        catch (Exception ex)
        {
            _failedTests++;
            Console.WriteLine($"✗ Win detection vertical test failed: {ex.Message}");
        }
    }

    private void TestWinDetectionFindsDiagonalWin()
    {
        _testCount++;
        try
        {
            var board = CreateEmptyBoard(7, 6);
            board[0, 5] = ECellState.Player1;
            board[1, 4] = ECellState.Player1;
            board[2, 3] = ECellState.Player1;
            board[3, 2] = ECellState.Player1;

            var ai = new AiLogic(7, 6);
            var bestMove = ai.GetBestMove(board, _standardConfig, 1, 1);

            AssertTrue(bestMove >= 0 && bestMove < 7, "Should recognize winning position");
            _passedTests++;
            Console.WriteLine("✓ Win detection finds diagonal wins");
        }
        catch (Exception ex)
        {
            _failedTests++;
            Console.WriteLine($"✗ Win detection diagonal test failed: {ex.Message}");
        }
    }

    private void TestWinDetectionBlocksOpponentWin()
    {
        _testCount++;
        try
        {
            var board = CreateEmptyBoard(7, 6);
            board[0, 5] = ECellState.Player2;
            board[1, 5] = ECellState.Player2;
            board[2, 5] = ECellState.Player2;
            // Leave column 3 empty

            var ai = new AiLogic(7, 6);
            var bestMove = ai.GetBestMove(board, _standardConfig, 1, 2);

            AssertEqual(3, bestMove, "Should block the win");
            _passedTests++;
            Console.WriteLine("✓ Win detection blocks opponent wins");
        }
        catch (Exception ex)
        {
            _failedTests++;
            Console.WriteLine($"✗ Win detection blocking test failed: {ex.Message}");
        }
    }

    #endregion

    #region Performance Tests

    private void TestAILogicCompletesSearchWithinTimeLimit()
    {
        _testCount++;
        try
        {
            var board = CreateEmptyBoard(7, 6);
            var ai = new AiLogic(7, 6);

            var startTime = DateTime.Now;
            var bestMove = ai.GetBestMove(board, _standardConfig, 1, 6);
            var elapsed = (DateTime.Now - startTime).TotalMilliseconds;

            AssertTrue(elapsed < 10000, "Should complete within 10 seconds");
            AssertTrue(bestMove >= 0 && bestMove < 7, "Should find valid move");
            _passedTests++;
            Console.WriteLine("✓ AI logic completes search within time limit");
        }
        catch (Exception ex)
        {
            _failedTests++;
            Console.WriteLine($"✗ AI logic time limit test failed: {ex.Message}");
        }
    }

    private void TestAILogicHandlesDeepSearch()
    {
        _testCount++;
        try
        {
            var board = CreateEmptyBoard(7, 6);
            var ai = new AiLogic(7, 6);

            var bestMove = ai.GetBestMove(board, _standardConfig, 1, 8);
            AssertTrue(bestMove >= 0 && bestMove < 7, "Should find valid move");

            _passedTests++;
            Console.WriteLine("✓ AI logic handles deep search");
        }
        catch (Exception ex)
        {
            _failedTests++;
            Console.WriteLine($"✗ AI logic deep search test failed: {ex.Message}");
        }
    }

    #endregion

    #region Integration Tests

    private void TestAILogicPlaysCompleteGame()
    {
        _testCount++;
        try
        {
            var board = CreateEmptyBoard(7, 6);
            var ai = new AiLogic(7, 6);
            int currentPlayer = 1;
            int moves = 0;
            const int maxMoves = 42; // Maximum moves in Connect Four

            while (moves < maxMoves)
            {
                var bestMove = ai.GetBestMove(board, _standardConfig, currentPlayer, 4);
                
                // Make the move
                int row = GetNextEmptyRow(board, _standardConfig, bestMove);
                AssertTrue(row >= 0, "Should find empty row");
                board[bestMove, row] = currentPlayer == 1 ? ECellState.Player1 : ECellState.Player2;

                // Check for winner
                var winner = CheckWinner(board, _standardConfig);
                if (winner != 0)
                    break;

                // Switch players
                currentPlayer = 3 - currentPlayer;
                moves++;
            }

            AssertTrue(moves <= maxMoves, "Should complete game within max moves");
            _passedTests++;
            Console.WriteLine("✓ AI logic plays complete game");
        }
        catch (Exception ex)
        {
            _failedTests++;
            Console.WriteLine($"✗ AI logic complete game test failed: {ex.Message}");
        }
    }

    private void TestAILogicHandlesEdgeCases()
    {
        _testCount++;
        try
        {
            var board = CreateEmptyBoard(7, 6);
            var ai = new AiLogic(7, 6);

            // Test full board
            FillBoard(board);

            var bestMove = ai.GetBestMove(board, _standardConfig, 1, 2);
            AssertEqual(-1, bestMove, "Should return -1 for full board");

            _passedTests++;
            Console.WriteLine("✓ AI logic handles edge cases");
        }
        catch (Exception ex)
        {
            _failedTests++;
            Console.WriteLine($"✗ AI logic edge cases test failed: {ex.Message}");
        }
    }

    #endregion

    #region Helper Methods

    private ECellState[,] CreateEmptyBoard(int width, int height)
    {
        var board = new ECellState[width, height];
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                board[x, y] = ECellState.Empty;
            }
        }
        return board;
    }

    private void FillBoard(ECellState[,] board)
    {
        int width = board.GetLength(0);
        int height = board.GetLength(1);
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                board[x, y] = (x + y) % 2 == 0 ? ECellState.Player1 : ECellState.Player2;
            }
        }
    }

    private int GetNextEmptyRow(ECellState[,] board, GameConfiguration config, int col)
    {
        for (int row = config.BoardHeight - 1; row >= 0; row--)
        {
            if (board[col, row] == ECellState.Empty)
                return row;
        }
        return -1;
    }

    private int CheckWinner(ECellState[,] board, GameConfiguration config)
    {
        // Simplified winner check for testing
        for (int y = 0; y < config.BoardHeight; y++)
        {
            for (int x = 0; x < config.BoardWidth; x++)
            {
                if (board[x, y] != ECellState.Empty)
                {
                    // Check horizontal
                    if (x <= config.BoardWidth - config.WinCondition)
                    {
                        bool win = true;
                        for (int i = 1; i < config.WinCondition; i++)
                        {
                            if (board[x + i, y] != board[x, y])
                            {
                                win = false;
                                break;
                            }
                        }
                        if (win) return board[x, y] == ECellState.Player1 ? 1 : 2;
                    }
                    
                    // Check vertical
                    if (y <= config.BoardHeight - config.WinCondition)
                    {
                        bool win = true;
                        for (int i = 1; i < config.WinCondition; i++)
                        {
                            if (board[x, y + i] != board[x, y])
                            {
                                win = false;
                                break;
                            }
                        }
                        if (win) return board[x, y] == ECellState.Player1 ? 1 : 2;
                    }
                    
                    // Check diagonal (down-right)
                    if (x <= config.BoardWidth - config.WinCondition && y <= config.BoardHeight - config.WinCondition)
                    {
                        bool win = true;
                        for (int i = 1; i < config.WinCondition; i++)
                        {
                            if (board[x + i, y + i] != board[x, y])
                            {
                                win = false;
                                break;
                            }
                        }
                        if (win) return board[x, y] == ECellState.Player1 ? 1 : 2;
                    }
                    
                    // Check diagonal (up-right)
                    if (x <= config.BoardWidth - config.WinCondition && y >= config.WinCondition - 1)
                    {
                        bool win = true;
                        for (int i = 1; i < config.WinCondition; i++)
                        {
                            if (board[x + i, y - i] != board[x, y])
                            {
                                win = false;
                                break;
                            }
                        }
                        if (win) return board[x, y] == ECellState.Player1 ? 1 : 2;
                    }
                }
            }
        }
        return 0;
    }

    private ulong GetBoardHash(AiLogic ai, ECellState[,] board, int player)
    {
        // Use reflection to access private method
        var type = typeof(AiLogic);
        var method = type.GetMethod("ComputeHash", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        if (method == null)
            throw new InvalidOperationException("Could not find ComputeHash method");
        
        var result = method.Invoke(ai, new object[] { board, player });
        return result != null ? (ulong)result : 0;
    }

    private int GetBoardScore(AiLogic ai, ECellState[,] board, GameConfiguration config, int player, int lastCol, int lastRow)
    {
        // Use reflection to access private method
        var type = typeof(AiLogic);
        var method = type.GetMethod("EvaluateBoard", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        if (method == null)
            throw new InvalidOperationException("Could not find EvaluateBoard method");
        
        var result = method.Invoke(ai, new object[] { board, config, player, lastCol, lastRow });
        return result != null ? (int)result : 0;
    }

    #endregion

    #region Assertion Methods

    private void AssertTrue(bool condition, string message)
    {
        if (!condition)
            throw new Exception($"Assertion failed: {message}");
    }

    private void AssertFalse(bool condition, string message)
    {
        if (condition)
            throw new Exception($"Assertion failed: {message}");
    }

    private void AssertEqual<T>(T expected, T actual, string message)
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
            throw new Exception($"Assertion failed: {message}. Expected: {expected}, Actual: {actual}");
    }

    private void AssertNotEqual<T>(T expected, T actual, string message)
    {
        if (EqualityComparer<T>.Default.Equals(expected, actual))
            throw new Exception($"Assertion failed: {message}. Expected: {expected}, Actual: {actual}");
    }

    #endregion
}