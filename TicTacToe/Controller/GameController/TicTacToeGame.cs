using TicTacToe.CommonEnum;
using TicTacToe.Controller;
using TicTacToe.GameStateHandler.ConcreteStates;
using TicTacToe.GameStateHandler.Context;
using TicTacToe.PlayerStrategies;
using TicTacToe.Utility;

namespace TicTacToe.Controller.GameController;


/// Orchestrates the full Tic Tac Toe game loop.
///
/// Design patterns at work:
///   Strategy Pattern — xStrategy / oStrategy are injected; the game loop
///                      calls MakeMove() without knowing what's behind it.
///   State   Pattern — GameContext tracks whose turn it is and whether the
///                     game has ended; the loop just checks IsGameOver.
///
/// The class has NO win-detection logic of its own — that lives in Board.
/// The class has NO input-reading logic of its own — that lives in the strategy.
/// TicTacToeGame is purely a coordinator.

public class TicTacToeGame : IBoardGames
{
    private readonly Board       _board;
    private readonly Player      _playerX;
    private readonly Player      _playerO;
    private readonly GameContext _gameContext;

    // Tracks whose turn it is; toggled by SwitchPlayer() after every move
    private Player _currentPlayer;

    public TicTacToeGame(
        IPlayerStrategy xStrategy,
        IPlayerStrategy oStrategy,
        int rows = 3,
        int cols = 3)
    {
        _board       = new Board(rows, cols);
        _playerX     = new Player(Symbol.X, xStrategy);
        _playerO     = new Player(Symbol.O, oStrategy);
        _gameContext = new GameContext(); // starts in XTurnState

        _currentPlayer = _playerX;
    }

    
    public void Play()
    {
        do
        {
            // Show the board before the current player makes their move
            _board.PrintBoard();

            Console.WriteLine($"Player {_currentPlayer.Symbol}'s turn.");

            Position move = _currentPlayer.PlayerStrategy.MakeMove(_board);

            // Write the symbol to the chosen cell
            _board.MakeMove(move, _currentPlayer.Symbol);

            // Board evaluates win/draw and transitions GameContext to the new state
            _board.CheckGameState(_gameContext, _currentPlayer);

            // Alternate the active player for the next iteration
            SwitchPlayer();

        } while (!_gameContext.IsGameOver);

        AnnounceResult();
    }

    // ── Private Helpers ────────────────────────────────────────────────────────

    /// Flips the active player after every move.
    private void SwitchPlayer()
    {
        _currentPlayer = (_currentPlayer == _playerX) ? _playerO : _playerX;
    }

    
    /// Prints the final board and displays the game outcome.
    private void AnnounceResult()
    {
        _board.PrintBoard();

        // Type-pattern matching — maps the terminal state type to a result message
        string result = _gameContext.CurrentState switch
        {
            XWonState => "╔══════════════════╗\n║  Player X wins!  ║\n╚══════════════════╝",
            OWonState => "╔══════════════════╗\n║  Player O wins!  ║\n╚══════════════════╝",
            DrawState => "╔══════════════════╗\n║   It's a draw!   ║\n╚══════════════════╝",
            _         => "Game over."  // unreachable, but required by exhaustive switch
        };

        Console.WriteLine(result);
        Console.WriteLine();
    }
}
