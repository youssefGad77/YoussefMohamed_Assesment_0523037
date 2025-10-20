using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using YoussefMohamed_Assesment_0523037.Models.DTOs;
using YoussefMohamed_Assesment_0523037.Repo.IRepo;

namespace YoussefMohamed_Assesment_0523037.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoachController : ControllerBase
    {
        readonly ICoachRepo _coachRepo;

        public CoachController(ICoachRepo coachRepo)
        {
            _coachRepo = coachRepo;
        }

        [HttpGet("GetCoachesTeam")]
        public async Task<IActionResult> GetAll()
        {
            var c = await _coachRepo.GetCoachesWithTeamGroupBySpecialization();
            if(c == null) return NotFound();

            var coaches = c.GroupBy(x => x.Specialization).Select(x => new
            {
                Specialization = x.Key,
                CoachName = x.First().Name,
                Team = x.Select(x=>x.Team).Select(p=> new Team_DTO_Get
                {
                    Id = p.Id,
                    Name = p.Name,
                    City = p.City,
                    CoachID = p.CoachID,
                    Players = p.Players?.Select(x=> new Player_DTO_Get
                    {
                        Id = x.Id,
                        FullName = x.FullName,
                        Position = x.Position,
                        Age = x.Age, 
                        TeamID = x.TeamID
                    }).ToList(),
                    Competitions = p.Competitions?.Select(x=>new Comptetion_DTO_Get
                    {
                        Id =x.Id,
                        Title = x.Title,
                        Location = x.Location,
                        Date = x.Date
                    }).ToList(),
                }).ToList(),
            }).ToList();

            return Ok(coaches);
        }

        [HttpGet("GetCoachTeamAndNumPlayers{id}")]
        public async Task<IActionResult> GetByID(int id)
        {
            var c = await _coachRepo.GetCoachTeamAndNumOfPlayers(id);

            if(c == null) return NotFound();

            var coach = new 
            {
                Id = id,
                Name = c.Name,
                Specialization = c.Specialization,
                ExperienceYears = c.ExperienceYears,
                Team = new 
                {
                    Id = c.Team.Id,
                    Name = c.Team.Name,
                    City = c.Team.City
                },
                NumOfPlayers = c.Team.Players?.Count(),
            };
            return Ok(coach);
        }
    }
}
