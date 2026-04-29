using TicTacToe.Utility;

namespace TicTacToe.PlayerStrategies;


/// Strategy Pattern — contract for how a player decides their next move.
///
/// TicTacToeGame only depends on this interface — it never knows if the
/// concrete strategy is a human typing at a console, a random bot, or a minimax AI.
/// To add a new player type, implement this interface and inject it at startup.

public interface IPlayerStrategy
{
    /// Asks the strategy to pick the next move given the current board.
    /// The Board is passed in so the strategy can inspect empty cells.
    Position MakeMove(Board board);
}
