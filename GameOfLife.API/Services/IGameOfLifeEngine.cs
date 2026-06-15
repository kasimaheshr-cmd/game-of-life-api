namespace GameOfLife.API.Services
{
    public interface IGameOfLifeEngine
    {
        bool[,] NextGeneration(bool[,] current);
        string ComputeHash(bool[,] state);
        bool IsExtinct(bool[,] state);
        bool[,] ConvertToGrid(bool[][] state);
        bool[][] ConvertToJagged(bool[,] grid);
    }
}