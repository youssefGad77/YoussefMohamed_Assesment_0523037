using Microsoft.EntityFrameworkCore;
using YoussefMohamed_Assesment_0523037.Models;
using YoussefMohamed_Assesment_0523037.Models.Data;
using YoussefMohamed_Assesment_0523037.Repo.IRepo;

namespace YoussefMohamed_Assesment_0523037.Repo
{
    public class TeamRepo : GenericRepo<Team>, ITeamRepo
    {
        public TeamRepo(AppDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Team>> GetTeamsNotInCompetition()
        {
            var team = await _Context.Teams.Include(x=>x.Players).Include(x=>x.Competitions).Where(x=>x.Competitions.Count() == 0).OrderByDescending(x=>x.Players.Count()).ToListAsync();
            return team;
        }

        public async Task<IEnumerable<Team>> GetYoung()
        {
            var t = await _Context.Teams.Include(x => x.Players).ToListAsync();
            return t;
        }
    }
}
