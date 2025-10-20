using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using YoussefMohamed_Assesment_0523037.Models;
using YoussefMohamed_Assesment_0523037.Models.DTOs;
using YoussefMohamed_Assesment_0523037.Repo.IRepo;

namespace YoussefMohamed_Assesment_0523037.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeamController : ControllerBase
    {
        readonly ITeamRepo _teamRepo;
        readonly ICoachRepo _coachRepo;

        public TeamController(ITeamRepo teamRepo, ICoachRepo coachRepo)
        {
            _teamRepo = teamRepo;
            _coachRepo = coachRepo;
        }

        [HttpPost]
        public async Task<IActionResult> CreateTeam(Team_DTO_Post dto)
        {
            if(!ModelState.IsValid) return BadRequest(ModelState);

            var c = await _coachRepo.GetById(dto.CoachID);
            if (c == null) return BadRequest("Invalid ID");

                        
                
                var team = new Team
                {
                    Name = dto.Name,
                    City = dto.City,
                    CoachID = dto.CoachID
                };

                await _teamRepo.Create(team);
                await _teamRepo.Save();

                return StatusCode(201);

            

        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var t = await _teamRepo.GetTeamsNotInCompetition();
            if(t == null) return NotFound();

            var team = t.Select(x => new 
            {
                Id = x.Id,
                Name = x.Name,
                City = x.City,
                CoachID = x.CoachID,
                NumOfPlayes = x.Players.Count()
            }).ToList();
            return Ok(team);
        }
    }
}
