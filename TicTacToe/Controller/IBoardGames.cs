namespace TicTacToe.Controller;

/// Implementing this interface keeps the entrypoint (Program.cs) decoupled from
/// Tic Tac Toe specifics — you could add Chess or Connect4 the same way.

public interface IBoardGames
{
    void Play();
}
