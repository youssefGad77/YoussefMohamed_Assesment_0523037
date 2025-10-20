using Microsoft.EntityFrameworkCore;
using YoussefMohamed_Assesment_0523037.Models;
using YoussefMohamed_Assesment_0523037.Models.Data;
using YoussefMohamed_Assesment_0523037.Repo.IRepo;

namespace YoussefMohamed_Assesment_0523037.Repo
{
    public class CoachRepo : GenericRepo<Coach>, ICoachRepo
    {
        public CoachRepo(AppDbContext context) : base(context)
        {
        }
        public async Task<IEnumerable<Coach>> GetCoachesWithTeamGroupBySpecialization()
        {
            var c = await _Context.Coaches.Include(x => x.Team).ThenInclude(x => x.Players).Include(x => x.Team).ThenInclude(x => x.Competitions).ToListAsync();
            return c;
        }




        public async Task<Coach> GetCoachTeamAndNumOfPlayers(int id)
        {
            var c = await _Context.Coaches.Include(x => x.Team).ThenInclude(x => x.Players).FirstOrDefaultAsync(x => x.Id == id);
            return c;
        }
    }
}
