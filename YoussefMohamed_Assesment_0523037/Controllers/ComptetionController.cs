using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using YoussefMohamed_Assesment_0523037.Repo.IRepo;

namespace YoussefMohamed_Assesment_0523037.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ComptetionController : ControllerBase
    {
        readonly ICompetitionRepo _competitionRepo;

        public ComptetionController(ICompetitionRepo competitionRepo)
        {
            _competitionRepo = competitionRepo;
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCom(int id)
        {
            var c = await _competitionRepo.GetById(id);
            if (c == null) return NotFound();

            _competitionRepo.Delete(c);
            await _competitionRepo.Save();

            return StatusCode(204);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var c = await _competitionRepo.GetCompetionsByLoc();
            if (c == null) return NotFound();

            var comps = c.GroupBy(x => x.Location).Select(x => new
            {
                Location = x.Key,
                TotalNumOfTeams = x.Select(x=>x.Teams).Count(),
                TotalNumOfPlayers = x.Select(x=>x.Teams?.Select(x=>x.Players?.Count()))
            }).ToList();
            return Ok(comps);
        }
    }
}
