using GameOfLife.API.Services;
using Xunit;

namespace GameOfLife.Tests
{
    public class GameOfLifeEngineTests
    {
        private readonly GameOfLifeEngine _engine = new();

        [Fact]
        public void NextGeneration_LonelyCellDies()
        {
            var grid = new bool[3, 3];
            grid[1, 1] = true;

            var next = _engine.NextGeneration(grid);

            Assert.False(next[1, 1]);
        }

        [Fact]
        public void NextGeneration_LiveCellWithTwoNeighborsSurvives()
        {
            var grid = new bool[3, 3];
            grid[1, 1] = true;
            grid[0, 1] = true;
            grid[1, 0] = true;

            var next = _engine.NextGeneration(grid);

            Assert.True(next[1, 1]);
        }

        [Fact]
        public void NextGeneration_LiveCellWithFourNeighborsDies()
        {
            var grid = new bool[3, 3];
            grid[1, 1] = true;
            grid[0, 1] = true;
            grid[1, 0] = true;
            grid[0, 0] = true;
            grid[2, 2] = true;

            var next = _engine.NextGeneration(grid);

            Assert.False(next[1, 1]);
        }

        [Fact]
        public void NextGeneration_DeadCellWithThreeNeighborsBecomeAlive()
        {
            var grid = new bool[3, 3];
            grid[0, 1] = true;
            grid[1, 0] = true;
            grid[1, 2] = true;

            var next = _engine.NextGeneration(grid);

            Assert.True(next[1, 1]);
        }

        [Fact]
        public void NextGeneration_BlinkerOscillatesCorrectly()
        {
            var grid = new bool[5, 5];
            grid[2, 1] = true;
            grid[2, 2] = true;
            grid[2, 3] = true;

            var next = _engine.NextGeneration(grid);

            // Should become vertical
            Assert.True(next[1, 2]);
            Assert.True(next[2, 2]);
            Assert.True(next[3, 2]);
            Assert.False(next[2, 1]);
            Assert.False(next[2, 3]);
        }

        [Fact]
        public void NextGeneration_BlinkerReturnsToOriginal()
        {
            var grid = new bool[5, 5];
            grid[2, 1] = true;
            grid[2, 2] = true;
            grid[2, 3] = true;

            var gen2 = _engine.NextGeneration(grid);
            var gen3 = _engine.NextGeneration(gen2);

            // Should be back to horizontal
            Assert.True(gen3[2, 1]);
            Assert.True(gen3[2, 2]);
            Assert.True(gen3[2, 3]);
            Assert.False(gen3[1, 2]);
            Assert.False(gen3[3, 2]);
        }

        [Fact]
        public void IsExtinct_AllDeadGrid_ReturnsTrue()
        {
            var grid = new bool[3, 3];
            Assert.True(_engine.IsExtinct(grid));
        }

        [Fact]
        public void IsExtinct_GridWithLiveCell_ReturnsFalse()
        {
            var grid = new bool[3, 3];
            grid[1, 1] = true;
            Assert.False(_engine.IsExtinct(grid));
        }

        [Fact]
        public void ComputeHash_SameGrid_ReturnsSameHash()
        {
            var grid = new bool[3, 3];
            grid[1, 1] = true;

            var hash1 = _engine.ComputeHash(grid);
            var hash2 = _engine.ComputeHash(grid);

            Assert.Equal(hash1, hash2);
        }

        [Fact]
        public void ComputeHash_DifferentGrids_ReturnsDifferentHash()
        {
            var grid1 = new bool[3, 3];
            grid1[1, 1] = true;

            var grid2 = new bool[3, 3];
            grid2[0, 0] = true;

            var hash1 = _engine.ComputeHash(grid1);
            var hash2 = _engine.ComputeHash(grid2);

            Assert.NotEqual(hash1, hash2);
        }

        [Fact]
        public void ConvertToGrid_And_Back_PreservesState()
        {
            var jagged = new bool[][]
            {
                new bool[] { true, false },
                new bool[] { false, true }
            };

            var grid = _engine.ConvertToGrid(jagged);
            var result = _engine.ConvertToJagged(grid);

            Assert.Equal(jagged[0][0], result[0][0]);
            Assert.Equal(jagged[0][1], result[0][1]);
            Assert.Equal(jagged[1][0], result[1][0]);
            Assert.Equal(jagged[1][1], result[1][1]);
        }
    }
}