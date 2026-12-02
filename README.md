# X/O Game — Tic Tac Toe (C# Windows Forms)

A desktop Tic Tac Toe game built with **C# and Windows Forms**, with a graphical board, two game modes and a score board.

## Features

- **Main menu** with two modes:
  - **1 Player:** play against the computer
  - **2 Player:** two players on the same computer
- **Score board** that counts each player's wins across rounds
- **Winning line highlight:** the three winning cells light up in green
- **Draw detection** when all cells are filled with no winner
- **Play Again** starts a new round and keeps the score; **Replay** resets the whole game and the score
- The board locks after a round ends, so no extra moves can be played
- Custom X and O images and a designed background

## How it works

- Each of the 9 cells is a button that stores its state (`?`, `X` or `O`) in its `Tag`.
- After every move the game checks all 8 possible lines (3 rows, 3 columns, 2 diagonals) for a winner.
- In 1 Player mode the computer picks a random free cell from a list of the remaining cells.
- Game state is kept in a `struct` (wins per player, number of moves, game over), and the current player in an `enum`.

## Screens

| Form | Purpose |
|---|---|
| `Form1` | Main menu: 1 Player, 2 Player, Exit |
| `Form2` | Player vs Computer |
| `Form3` | Player vs Player |

## Technologies

- C# / .NET Framework 4.7.2
- Windows Forms
- Event-driven programming, `enum`, `struct`, `List<T>`, `Random`

## How to run

1. Open `XOGAME.sln` in Visual Studio.
2. Press `F5`.
