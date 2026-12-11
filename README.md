# N-Queens Solver

We built this C# Windows Forms app as a group school project to visualize the N-Queens problem. The app finds every way to place N queens on an N × N chessboard so that no two share a row, column, or diagonal.

![The N-Queens Solver showing solution 13 on an 8 × 8 chessboard](assets/screenshot.png)

## Run locally

The app requires Windows and the .NET 10 SDK. Run this command from the repository root.

```bash
dotnet run --project "Postavljanje n dama na tabli/Postavljanje n dama na tabli.csproj"
```

## Explore the solutions

1. Choose a board size from 4 to 14 and click **Generiši** (Generate).
2. Use the scrollbar below the board to browse solutions. The number above the board shows the current solution.
3. Click **Sačuvaj kao sliku** (Save as image) to save the displayed board.

## How the solver works

The solver uses recursive backtracking. It places one queen per row and skips any square whose column or diagonal is already occupied. When it reaches a dead end or records a complete solution, it removes the last queen and tries the next placement.

## License

This project is licensed under the MIT License.

See the [LICENSE](LICENSE) file for details.
