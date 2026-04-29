using TicTacToe.CommonEnum;
using TicTacToe.GameStateHandler.ConcreteStates;
using TicTacToe.GameStateHandler.Context;

namespace TicTacToe.Utility;


/// Represents the Tic Tac Toe game board and owns all board-related logic.
///
/// Responsibilities:
///   1. Store a 2-D grid of nullable Symbols (null = empty cell).
///   2. Expose IsCellEmpty() for strategies to validate moves.
///   3. Accept and apply moves via MakeMove().
///   4. Evaluate win / draw conditions and update the GameContext state.
///   5. Render the board to the console after every move.
///
/// Win evaluation: O(rows + cols) — scans only rows, columns, and both diagonals.

public class Board
{
    private readonly Symbol?[,] _grid;

    public int Rows { get; }

    public int Cols { get; }

    public Board(int rows, int cols)
    {
        Rows = rows;
        Cols = cols;
        _grid = new Symbol?[rows, cols];
    }


    //Returns true if the cell at (row, col) has not been claimed.</summary>
    public bool IsCellEmpty(int row, int col) => _grid[row, col] is null;

    
    /// Places <paramref name="symbol"/> at the given <paramref name="move"/>.
    /// The caller (HumanPlayerStrategy) is responsible for pre-validating the position.
    public void MakeMove(Position move, Symbol symbol)
    {
        _grid[move.Row, move.Col] = symbol;
    }

    
    /// Evaluates the board after <paramref name="lastPlayer"/>'s move and transitions
    /// the <paramref name="context"/> to the correct next state:
    /// XWonState, OWonState, DrawState, or the opposing player's turn state.
    
    public void CheckGameState(GameContext context, Player lastPlayer)
    {
        if (HasWon(lastPlayer.Symbol))
        {
            // Terminal: the player who just moved completed a winning line
            context.SetState(lastPlayer.Symbol == Symbol.X
                ? new XWonState()
                : new OWonState());
            return;
        }

        if (IsBoardFull())
        {
            // Terminal: no winner and no empty cells → draw
            context.SetState(new DrawState());
            return;
        }

        // Non-terminal: game continues — flip to the other player's turn
        context.SetState(lastPlayer.Symbol == Symbol.X
            ? new OTurnState()   // X just moved → now O's turn
            : new XTurnState()); // O just moved → now X's turn
    }

    // ── Win & Draw Detection ───────────────────────────────────────────────────
    private bool HasWon(Symbol symbol)
    {
        // Check every row  (step across columns: dRow=0, dCol=1)
        for (int r = 0; r < Rows; r++)
            if (CheckLine(symbol, r, 0, 0, 1)) return true;

        // Check every column (step down rows: dRow=1, dCol=0)
        for (int c = 0; c < Cols; c++)
            if (CheckLine(symbol, 0, c, 1, 0)) return true;

        // Check diagonals — only defined for square boards
        if (Rows == Cols)
        {
            // Main diagonal: top-left → bottom-right (dRow=1, dCol=1)
            if (CheckLine(symbol, 0, 0, 1, 1)) return true;

            // Anti-diagonal: top-right → bottom-left (dRow=1, dCol=-1)
            if (CheckLine(symbol, 0, Cols - 1, 1, -1)) return true;
        }

        return false;
    }

    
    /// Walks a line starting at (startRow, startCol), stepping by (dRow, dCol) each
    /// iteration. Returns true if every cell on that line belongs to <paramref name="symbol"/>.
    ///
    /// Generic direction vector approach — one method covers rows, columns, and diagonals.
    
  private bool CheckLine(Symbol symbol, int startRow, int startCol, int dRow, int dCol)
    {
        // For row scans we take Cols steps; for column scans we take Rows steps.
        // For square-board diagonal scans either value is identical.
        int steps = dRow == 0 ? Cols : Rows;

        for (int i = 0; i < steps; i++)
        {
            int r = startRow + i * dRow;
            int c = startCol + i * dCol;
            if (_grid[r, c] != symbol) return false;
        }

        return true; // every cell in this line matched
    }

    //Returns true when every cell on the board has been filled.</summary>
    private bool IsBoardFull()
    {
        for (int r = 0; r < Rows; r++)
            for (int c = 0; c < Cols; c++)
                if (_grid[r, c] is null) return false;
        return true;
    }

 
    
    public void PrintBoard()
    {
        Console.WriteLine();
        string separator = new string('-', Cols * 4 + 1);

        for (int r = 0; r < Rows; r++)
        {
            for (int c = 0; c < Cols; c++)
            {
                string cell = _grid[r, c] switch
                {
                    Symbol.X => " X ",
                    Symbol.O => " O ",
                    _        => " . "  // null = unoccupied
                };

                Console.Write(cell);

                // Column separator — skip after the last column
                if (c < Cols - 1) Console.Write("|");
            }

            Console.WriteLine();

            // Row separator — skip after the last row
            if (r < Rows - 1) Console.WriteLine(separator);
        }

        Console.WriteLine();
    }
}
