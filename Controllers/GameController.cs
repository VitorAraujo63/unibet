using Microsoft.AspNetCore.Mvc;
using UniBet.DTOs;
using UniBet.Entities;
using UniBet.Interfaces.IServices;

namespace UniBet.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class GameController : ControllerBase
    {
        private readonly IGameService _service;

        public GameController(IGameService service)
        {
            _service = service;
        }

        [HttpPost]
        public IActionResult CreateGame([FromBody] GameDTO gameDto)
        {
            try
            {
                _service.createGame(gameDto);
                return Created();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpDelete]
        public IActionResult DeleteGame([FromQuery] int Id)
        {
            try
            {
                _service.deleteGame(Id);
                return NoContent();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPut]
        public IActionResult UpdateGame([FromQuery] int Id, [FromBody] GameDTO gameDto)
        {
            try
            {
                _service.updateGame(Id, gameDto);
                return NoContent();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpGet]
        public IActionResult GetGameById(int Id)
        {
            try
            {
                Game gameResponse = _service.getGameById(Id);
                return Ok(gameResponse);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpGet("GetAll")]
        public IActionResult GetAllGames()
        {
            try
            {
                List<Game> gameResponse = _service.getAllGames();
                return Ok(gameResponse);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
    }
}