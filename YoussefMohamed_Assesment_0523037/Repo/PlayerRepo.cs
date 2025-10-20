using Microsoft.EntityFrameworkCore;
using YoussefMohamed_Assesment_0523037.Models;
using YoussefMohamed_Assesment_0523037.Models.Data;
using YoussefMohamed_Assesment_0523037.Repo.IRepo;

namespace YoussefMohamed_Assesment_0523037.Repo
{
    public class PlayerRepo : GenericRepo<Player>, IPlayerRepo
    {
        public PlayerRepo(AppDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Player>> GetPlayersGroupedByTeamsReturnYoungestOne()
        {
            var p = await _Context.Players.Include(x => x.Team).OrderBy(x => x.Age).Take(1).ToListAsync();
            return p; 

        }
    }
}
