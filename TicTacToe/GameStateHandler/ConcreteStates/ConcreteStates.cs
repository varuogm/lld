using TicTacToe.GameStateHandler;

namespace TicTacToe.GameStateHandler.ConcreteStates;


/// It is X's turn — game is still in progress.
public class XTurnState : IGameState
{
    public bool IsGameOver => false;
}

/// It is O's turn — game is still in progress.
public class OTurnState : IGameState
{
    public bool IsGameOver => false;
}

/// Player X has completed a winning line. Terminal state.
public class XWonState : IGameState
{
    public bool IsGameOver => true;
}

/// Player O has completed a winning line. Terminal state.
public class OWonState : IGameState
{
    public bool IsGameOver => true;
}

public class DrawState : IGameState
{
    // Game IS over — board full, no winner
    public bool IsGameOver => true;
}
