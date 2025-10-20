using YoussefMohamed_Assesment_0523037.Models;

namespace YoussefMohamed_Assesment_0523037.Repo.IRepo
{
    public interface ICompetitionRepo : IGenericRepo<Competition>
    {
        Task<IEnumerable<Competition>> GetCompetionsByLoc();
    }
}
