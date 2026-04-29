namespace TicTacToe.GameStateHandler;


/// State Pattern — defines the contract every game state must fulfil.
/// Concrete states: XTurnState, OTurnState, XWonState, OWonState, DrawState.
/// GameContext holds the active IGameState and transitions between them.

public interface IGameState
{
    bool IsGameOver { get; }
}
