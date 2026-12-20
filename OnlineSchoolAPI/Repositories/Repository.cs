using OnlineSchoolAPI.Data;
using Microsoft.EntityFrameworkCore;

namespace OnlineSchoolAPI.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly AppDbContext _context;
        private readonly DbSet<T> _set;

        public Repository(AppDbContext context)
        {
            _context = context;
            _set = _context.Set<T>();
        }

        public async Task AddAsync(T entity)
        {
            await _set.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<T>> GetAllAsync() => await _set.ToListAsync();

        public async Task<T?> GetByIdAsync(int id) => await _set.FindAsync(id);

        public async Task RemoveAsync(T entity) => _set.Remove(entity);

        public async Task UpdateAsync(T entity) => _set.Update(entity);
    }
}