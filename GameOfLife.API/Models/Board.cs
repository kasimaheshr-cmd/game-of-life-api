namespace GameOfLife.API.Models
{
    public class Board
    {
        public Guid Id { get; set; }
        public string CurrentState { get; set; } = string.Empty;
        public int Rows { get; set; }
        public int Cols { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}