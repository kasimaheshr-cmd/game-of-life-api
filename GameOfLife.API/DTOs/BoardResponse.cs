namespace GameOfLife.API.DTOs
{
    public class BoardResponse
    {
        public Guid Id { get; set; }
        public bool[][] State { get; set; } = Array.Empty<bool[]>();
        public int Rows { get; set; }
        public int Cols { get; set; }
        public int GenerationsComputed { get; set; }
        public string? TerminationReason { get; set; }
    }
}