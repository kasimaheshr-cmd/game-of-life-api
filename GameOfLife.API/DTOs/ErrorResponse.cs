namespace GameOfLife.API.DTOs
{
    public class ErrorResponse
    {
        public string Error { get; set; } = string.Empty;
        public int AttemptsMade { get; set; }
    }
}