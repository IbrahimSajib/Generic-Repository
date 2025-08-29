using GenericRepository.Data;
using Microsoft.EntityFrameworkCore;

namespace GenericRepository.Repository
{
    public class GenericRepository<T>(DataContext db) : IGenericRepository<T> where T : class
    {
        private readonly DbSet<T> _dbSet = db.Set<T>();

        public async Task<List<T>> GetAllAsync() => await _dbSet.ToListAsync();
        public async Task<T?> GetByIdAsync(int id) => await _dbSet.FindAsync(id);
        public async Task<bool> AddAsync(T entity)
        {
            try
            {
                await _dbSet.AddAsync(entity);
                return await SaveChangesAsync() > 0;
            }
            catch
            {
                return false;
            }
        }
        public async Task<bool> UpdateAsync(T entity)
        {
            try
            {
                _dbSet.Update(entity);
                return await SaveChangesAsync() > 0;
            }
            catch
            {
                return false;
            }
        }
        public async Task<bool> DeleteAsync(T entity)
        {
            try
            {
                _dbSet.Remove(entity);
                return await db.SaveChangesAsync() > 0;
            }
            catch
            {
                return false;
            }
        }
        public async Task<int>SaveChangesAsync() => await db.SaveChangesAsync();
    }

}
