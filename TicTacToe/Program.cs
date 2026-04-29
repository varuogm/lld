using TicTacToe.Controller.GameController;
using TicTacToe.PlayerStrategies.ConcreteStrategies;

// Entry point
// Wires up the two player strategies and hands them to TicTacToeGame.

Console.WriteLine("╔═══════════════════════════╗");
Console.WriteLine("║   TIC TAC TOE — LLD       ║");
Console.WriteLine("║   CWA Design  |  .NET 8   ║");
Console.WriteLine("╚═══════════════════════════╝");
Console.WriteLine();
Console.WriteLine("  Two human players. X goes first.");
Console.WriteLine("  Input format: row col  (e.g. '1 2' for row 1, col 2)");
Console.WriteLine();

var xStrategy = new HumanPlayerStrategy();
var oStrategy = new HumanPlayerStrategy();

var game = new TicTacToeGame(xStrategy, oStrategy, rows: 3, cols: 3);
game.Play();
