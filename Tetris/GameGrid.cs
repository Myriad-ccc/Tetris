using System.Media;
using System.Windows;

namespace Tetris
{
    public class GameGrid
    {
        private readonly int[,] grid;
        public int Rows { get; }
        public int Cols { get; }

        public int this[int r, int c]
        {
            get => grid[r, c];
            set => grid[r, c] = value;
        }

        public GameGrid(int rows, int cols)
        {
            Rows = rows;
            Cols = cols;
            grid = new int[rows, cols];
        }

        public bool InsideGrid(int r, int c) =>
            r >= 0 && r < Rows &&
            c >= 0 && c < Cols;

        public bool EmptyCell(int r, int c) => InsideGrid(r, c) && grid[r, c] == 0;

        public bool FullRow(int r)
        {
            for (int c = 0; c < Cols; c++)
                if (grid[r, c] == 0)
                    return false;
            return true;
        }

        public bool EmptyRow(int r)
        {
            for (int c = 0; c < Cols; c++)
                if (grid[r, c] != 0)
                    return false;
            return true;
        }

        private void ClearRow(int r)
        {
            for (int c = 0; c < Cols; c++)
                grid[r, c] = 0;
        }

        private void MoveRowDown(int r, int num)
        {
            for (int c = 0; c < Cols; c++)
            {
                grid[r + num, c] = grid[r, c];
                grid[r, c] = 0;
            }
        }
        public int ClearFullRows()
        {
            int cleared = 0;

            for (int r = Rows - 1; r >= 0; r--)
            {
                if (FullRow(r))
                {
                    ClearRow(r);
                    cleared++;
                }
                else if (cleared > 0)
                    MoveRowDown(r, cleared);
            }
            return cleared;
        }
    }
}
