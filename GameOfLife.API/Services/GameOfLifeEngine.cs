using System.Security.Cryptography;
using System.Text;

namespace GameOfLife.API.Services
{
    public class GameOfLifeEngine : IGameOfLifeEngine
    {
        public bool[,] NextGeneration(bool[,] current)
        {
            int rows = current.GetLength(0);
            int cols = current.GetLength(1);
            bool[,] next = new bool[rows, cols];

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    int neighbors = CountLiveNeighbors(current, r, c);
                    bool isAlive = current[r, c];

                    next[r, c] = isAlive switch
                    {
                        true => neighbors == 2 || neighbors == 3,
                        false => neighbors == 3
                    };
                }
            }
            return next;
        }

        public bool IsExtinct(bool[,] state)
        {
            int rows = state.GetLength(0);
            int cols = state.GetLength(1);

            for (int r = 0; r < rows; r++)
                for (int c = 0; c < cols; c++)
                    if (state[r, c]) return false;

            return true;
        }

        public string ComputeHash(bool[,] state)
        {
            var sb = new StringBuilder();
            int rows = state.GetLength(0);
            int cols = state.GetLength(1);

            for (int r = 0; r < rows; r++)
                for (int c = 0; c < cols; c++)
                    sb.Append(state[r, c] ? '1' : '0');

            byte[] bytes = Encoding.UTF8.GetBytes(sb.ToString());
            byte[] hash = SHA256.HashData(bytes);
            return Convert.ToHexString(hash);
        }

        public bool[,] ConvertToGrid(bool[][] jagged)
        {
            int rows = jagged.Length;
            int cols = jagged[0].Length;
            bool[,] grid = new bool[rows, cols];

            for (int r = 0; r < rows; r++)
                for (int c = 0; c < cols; c++)
                    grid[r, c] = jagged[r][c];

            return grid;
        }

        public bool[][] ConvertToJagged(bool[,] grid)
        {
            int rows = grid.GetLength(0);
            int cols = grid.GetLength(1);
            bool[][] jagged = new bool[rows][];

            for (int r = 0; r < rows; r++)
            {
                jagged[r] = new bool[cols];
                for (int c = 0; c < cols; c++)
                    jagged[r][c] = grid[r, c];
            }
            return jagged;
        }

        private int CountLiveNeighbors(bool[,] grid, int row, int col)
        {
            int count = 0;
            int rows = grid.GetLength(0);
            int cols = grid.GetLength(1);

            for (int dr = -1; dr <= 1; dr++)
            {
                for (int dc = -1; dc <= 1; dc++)
                {
                    if (dr == 0 && dc == 0) continue;

                    int r = row + dr;
                    int c = col + dc;

                    if (r >= 0 && r < rows && c >= 0 && c < cols)
                        count += grid[r, c] ? 1 : 0;
                }
            }
            return count;
        }
    }
}