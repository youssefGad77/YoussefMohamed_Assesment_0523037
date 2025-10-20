using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using YoussefMohamed_Assesment_0523037.Models.DTOs;
using YoussefMohamed_Assesment_0523037.Repo.IRepo;

namespace YoussefMohamed_Assesment_0523037.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlayerController : ControllerBase
    {
        readonly IPlayerRepo _playerRepo;
        readonly ITeamRepo _teamRepo;

        public PlayerController(IPlayerRepo playerRepo , ITeamRepo te)
        {
            _playerRepo = playerRepo;
            _teamRepo = te;
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePlayer(int id , Player_DTO_Update dto)
        {
            var player = await _playerRepo.GetById(id);
            if (player == null) return BadRequest();

            player.Position = dto.Position;

             _playerRepo.Update(player);
            await _playerRepo.Save();

            return Ok("Updated Success");

        }

        //[HttpGet]
        //public async Task<IActionResult> GetAll()
        //{
        //    var player = await _playerRepo.GetPlayersGroupedByTeamsReturnYoungestOne();

        //    if (player == null) return NotFound();

        //    var players = player.Select(x => new
        //    {
        //        Team = x.Team.Name,
        //        YoungestPlayerID= x.Id,
        //        YoungestPlayerName = x.FullName,
        //        YoungestPlayerAge = x.Age,
        //        YoungestPlayerPos = x.Position
                
        //    }).GroupBy(x=>x.Team).ToList();
        //    return Ok(players);
        //}
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var team = await _teamRepo.GetYoung();
            if(team == null) return NotFound();

            var res = team.Select(x=> new 
            {
                Name = x.Name,
                Players = x.Players.Select(x=> new Player_DTO_GetY
                {
                    Id = x.Id,
                    FullName = x.FullName,
                    Age = x.Age,
                    Position = x.Position
                }).OrderBy(x=>x.Age).Take(1).ToList(),
            }).GroupBy(x=>x.Name).ToList();

            return Ok(res);
        }
    }
}
