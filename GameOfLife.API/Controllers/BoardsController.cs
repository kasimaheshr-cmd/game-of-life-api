using GameOfLife.API.DTOs;
using GameOfLife.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace GameOfLife.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BoardsController : ControllerBase
    {
        private readonly IBoardService _boardService;
        private readonly ILogger<BoardsController> _logger;

        public BoardsController(
            IBoardService boardService,
            ILogger<BoardsController> logger)
        {
            _boardService = boardService;
            _logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> UploadBoard(
            [FromBody] UploadBoardRequest request)
        {
            if (request.State == null || request.State.Length == 0)
                return BadRequest(new { Error = "State cannot be empty" });

            var result = await _boardService.UploadBoardAsync(request);
            return CreatedAtAction(
                nameof(GetNextState),
                new { id = result.Id },
                result);
        }

        [HttpGet("{id}/next")]
        public async Task<IActionResult> GetNextState(Guid id)
        {
            var result = await _boardService.GetNextStateAsync(id);
            return Ok(result);
        }

        [HttpGet("{id}/states/{x}")]
        public async Task<IActionResult> GetStatesAway(Guid id, int x)
        {
            if (x <= 0)
                return BadRequest(
                    new { Error = "x must be greater than 0" });

            var result = await _boardService.GetStatesAwayAsync(id, x);
            return Ok(result);
        }

        [HttpGet("{id}/final")]
        public async Task<IActionResult> GetFinalState(
            Guid id,
            [FromQuery] int maxIterations = 1000)
        {
            if (maxIterations <= 0)
                return BadRequest(
                    new { Error = "maxIterations must be greater than 0" });

            var result = await _boardService
                .GetFinalStateAsync(id, maxIterations);
            return Ok(result);
        }
    }
}