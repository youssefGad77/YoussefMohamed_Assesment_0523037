using YoussefMohamed_Assesment_0523037.Models;

namespace YoussefMohamed_Assesment_0523037.Repo.IRepo
{
    public interface ICoachRepo :IGenericRepo<Coach>
    {
        Task<IEnumerable<Coach>> GetCoachesWithTeamGroupBySpecialization();

        Task<Coach> GetCoachTeamAndNumOfPlayers(int id);

        
    }
}
