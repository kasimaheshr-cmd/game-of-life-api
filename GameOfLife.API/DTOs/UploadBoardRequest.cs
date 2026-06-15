namespace GameOfLife.API.DTOs
{
    public class UploadBoardRequest
    {
        public bool[][] State { get; set; } = Array.Empty<bool[]>();
    }
}