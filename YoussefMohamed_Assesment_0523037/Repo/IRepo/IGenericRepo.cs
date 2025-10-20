namespace YoussefMohamed_Assesment_0523037.Repo.IRepo
{
    public interface IGenericRepo<T>where T : class
    {
        Task<IEnumerable<T>> GetAll();
        Task<T> GetById(int id);
        Task Create(T entity);
        void Update(T entity);
        void Delete(T entity);

        Task Save();
    }
}
