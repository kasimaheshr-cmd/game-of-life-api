using GameOfLife.API.DTOs;

namespace GameOfLife.API.Services
{
    public interface IBoardService
    {
        Task<BoardResponse> UploadBoardAsync(UploadBoardRequest request);
        Task<BoardResponse> GetNextStateAsync(Guid id);
        Task<BoardResponse> GetStatesAwayAsync(Guid id, int x);
        Task<BoardResponse> GetFinalStateAsync(Guid id, int maxIterations);
    }
}