using YoussefMohamed_Assesment_0523037.Models;

namespace YoussefMohamed_Assesment_0523037.Repo.IRepo
{
    public interface ITeamRepo : IGenericRepo<Team>
    {
        Task<IEnumerable<Team>> GetTeamsNotInCompetition();

        Task<IEnumerable<Team>> GetYoung();
    }
}
