using GameOfLife.API.Data;
using GameOfLife.API.DTOs;
using GameOfLife.API.Models;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace GameOfLife.API.Services
{
    public class BoardService : IBoardService
    {
        private readonly GameOfLifeDbContext _db;
        private readonly IGameOfLifeEngine _engine;
        private readonly int _maxIterations;

        public BoardService(
            GameOfLifeDbContext db,
            IGameOfLifeEngine engine,
            IConfiguration configuration)
        {
            _db = db;
            _engine = engine;
            _maxIterations = configuration
                .GetValue<int>("GameOfLife:MaxIterations", 1000);
        }

        public async Task<BoardResponse> UploadBoardAsync(
            UploadBoardRequest request)
        {
            var board = new Board
            {
                Id = Guid.NewGuid(),
                Rows = request.State.Length,
                Cols = request.State[0].Length,
                CurrentState = JsonSerializer
                    .Serialize(request.State),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _db.Boards.Add(board);
            await _db.SaveChangesAsync();

            return MapToResponse(board, 0);
        }

        public async Task<BoardResponse> GetNextStateAsync(Guid id)
        {
            var board = await GetBoardOrThrowAsync(id);
            var current = DeserializeGrid(board.CurrentState);
            var next = _engine.NextGeneration(current);

            await UpdateBoardAsync(board, next);

            return MapToResponse(board, 1);
        }

        public async Task<BoardResponse> GetStatesAwayAsync(
            Guid id, int x)
        {
            var board = await GetBoardOrThrowAsync(id);
            var current = DeserializeGrid(board.CurrentState);

            for (int i = 0; i < x; i++)
                current = _engine.NextGeneration(current);

            await UpdateBoardAsync(board, current);

            return MapToResponse(board, x);
        }

        public async Task<BoardResponse> GetFinalStateAsync(
            Guid id, int maxIterations)
        {
            var board = await GetBoardOrThrowAsync(id);
            var current = DeserializeGrid(board.CurrentState);
            var seenStates = new HashSet<string>();
            int generations = 0;

            for (int i = 0; i < maxIterations; i++)
            {
                string hash = _engine.ComputeHash(current);

                if (!seenStates.Add(hash))
                {
                    await UpdateBoardAsync(board, current);
                    return MapToResponse(
                        board,
                        generations,
                        "cycle_detected");
                }

                if (_engine.IsExtinct(current))
                {
                    await UpdateBoardAsync(board, current);
                    return MapToResponse(
                        board,
                        generations,
                        "extinction");
                }

                current = _engine.NextGeneration(current);
                generations++;
            }

            throw new InvalidOperationException(
                $"Board did not reach final state " +
                $"after {maxIterations} iterations");
        }

        private async Task<Board> GetBoardOrThrowAsync(Guid id)
        {
            var board = await _db.Boards.FindAsync(id);
            if (board == null)
                throw new KeyNotFoundException(
                    $"Board {id} not found");
            return board;
        }

        private async Task UpdateBoardAsync(
            Board board, bool[,] newState)
        {
            board.CurrentState = JsonSerializer
                .Serialize(_engine.ConvertToJagged(newState));
            board.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
        }

        private bool[,] DeserializeGrid(string json)
        {
            var jagged = JsonSerializer
                .Deserialize<bool[][]>(json)!;
            return _engine.ConvertToGrid(jagged);
        }

        private BoardResponse MapToResponse(
            Board board,
            int generations,
            string? terminationReason = null)
        {
            var state = JsonSerializer
                .Deserialize<bool[][]>(board.CurrentState)!;

            return new BoardResponse
            {
                Id = board.Id,
                State = state,
                Rows = board.Rows,
                Cols = board.Cols,
                GenerationsComputed = generations,
                TerminationReason = terminationReason
            };
        }
    }
}