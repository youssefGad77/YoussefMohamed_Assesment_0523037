using Microsoft.EntityFrameworkCore;
using YoussefMohamed_Assesment_0523037.Models.Data;
using YoussefMohamed_Assesment_0523037.Repo.IRepo;

namespace YoussefMohamed_Assesment_0523037.Repo
{
    public class GenericRepo<T> : IGenericRepo<T> where T : class
    {
        protected readonly AppDbContext _Context;
        readonly DbSet<T> db;

        public GenericRepo(AppDbContext context)
        {
            _Context = context;
            db = _Context.Set<T>();
        }

        public async Task Create(T entity)
        {
            await db.AddAsync(entity);
        }

        public void Delete(T entity)
        {
            db.Remove(entity);
        }

        public async Task<IEnumerable<T>> GetAll()
        {
            return await db.ToListAsync();
        }

        public async Task<T> GetById(int id)
        {
            return await db.FindAsync(id);
        }

        public async Task Save()
        {
            await _Context.SaveChangesAsync();
        }

        public void Update(T entity)
        {
            db.Update(entity);
        }
    }
}
