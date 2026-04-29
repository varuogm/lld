using TicTacToe.CommonEnum;
using TicTacToe.PlayerStrategies;

namespace TicTacToe.Utility;

/// Represents one of the two players in the game.
/// All move decision logic lives inside the strategy (Strategy Pattern).

public class Player
{
    public Symbol Symbol { get; }
    public IPlayerStrategy PlayerStrategy { get; }
    public Player(Symbol symbol, IPlayerStrategy strategy)
    {
        Symbol = symbol;
        PlayerStrategy = strategy;
    }
}
