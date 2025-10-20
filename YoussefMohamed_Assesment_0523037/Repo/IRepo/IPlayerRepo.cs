using YoussefMohamed_Assesment_0523037.Models;

namespace YoussefMohamed_Assesment_0523037.Repo.IRepo
{
    public interface IPlayerRepo : IGenericRepo<Player>
    {
        Task<IEnumerable<Player>> GetPlayersGroupedByTeamsReturnYoungestOne();
    }
}
