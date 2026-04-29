using TicTacToe.GameStateHandler.ConcreteStates;

namespace TicTacToe.GameStateHandler.Context;

/// Context for the State Pattern. Owns the current IGameState and exposes
/// SetState() for transitions and IsGameOver for the game loop.
///
/// Starts in XTurnState — X always goes first.
/// Board.CheckGameState() calls SetState() after every move.
/// TicTacToeGame queries IsGameOver each iteration to decide whether to continue.
/// After the loop, TicTacToeGame reads CurrentState to announce the result.
public class GameContext
{
    /// The live game state. Starts as XTurnState; transitions after every move.
    public IGameState CurrentState { get; private set; }

    public GameContext()
    {
        // X moves first — mirrors Java: currentPlayer = playerX in TicTacToeGame ctor
        CurrentState = new XTurnState();
    }

    /// Returns true once the game reaches a terminal state (win or draw).
    public bool IsGameOver => CurrentState.IsGameOver;

    /// Transitions the context to a new state.
    public void SetState(IGameState newState)
    {
        CurrentState = newState;
    }
}
