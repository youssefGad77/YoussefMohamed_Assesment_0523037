using Microsoft.EntityFrameworkCore;
using YoussefMohamed_Assesment_0523037.Models;
using YoussefMohamed_Assesment_0523037.Models.Data;
using YoussefMohamed_Assesment_0523037.Repo.IRepo;

namespace YoussefMohamed_Assesment_0523037.Repo
{
    public class CompetitionRepo : GenericRepo<Competition>, ICompetitionRepo
    {
        public CompetitionRepo(AppDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Competition>> GetCompetionsByLoc()
        {
            var c = await _Context.Competitions.Include(x=>x.Teams).ThenInclude(x=>x.Players).ToListAsync();
            return c;
        }
    }
}
