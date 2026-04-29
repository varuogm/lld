using TicTacToe.Utility;

namespace TicTacToe.PlayerStrategies.ConcreteStrategies;


/// Concrete Strategy for a human player who types row/col via the console.
///
/// Reads two integers from stdin, validates bounds and cell availability,
/// and keeps prompting until a legal position is entered.
/// All validation is self-contained here — Board and TicTacToeGame stay clean.

public class HumanPlayerStrategy : IPlayerStrategy
{
    public Position MakeMove(Board board)
    {
        while (true)
        {
            Console.Write("  Enter row and column (0-based, e.g. '1 2'): ");
            string? line = Console.ReadLine();

            // Guard: null on EOF or empty line
            if (string.IsNullOrWhiteSpace(line))
            {
                Console.WriteLine("  Input cannot be empty. Try again.");
                continue;
            }

            string[] parts = line.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);

            // Must be exactly two tokens
            if (parts.Length < 2 ||
                !int.TryParse(parts[0], out int row) ||
                !int.TryParse(parts[1], out int col))
            {
                Console.WriteLine("  Invalid format. Enter two integers separated by a space.");
                continue;
            }

            // Validate within board bounds
            if (row < 0 || row >= board.Rows || col < 0 || col >= board.Cols)
            {
                Console.WriteLine($"  Out of bounds. Valid range: row 0–{board.Rows - 1}, col 0–{board.Cols - 1}.");
                continue;
            }

            // Validate the cell is not already occupied
            if (!board.IsCellEmpty(row, col))
            {
                Console.WriteLine("  Cell already occupied. Choose an empty cell.");
                continue;
            }

            // Valid move — return the position to the caller
            return new Position(row, col);
        }
    }
}
