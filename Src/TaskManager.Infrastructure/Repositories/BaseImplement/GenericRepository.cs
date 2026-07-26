using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using TaskManager.Core.Interfaces.Repos.BaseRepo;
using TaskManager.Infrastructure.Data.Context;

namespace TaskManager.Infrastructure.Repositories.BaseImplement
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        private readonly AppDbContext _context;
        private readonly DbSet<T> _dbSet;

        public GenericRepository(AppDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        public async Task<T> AddAsync(T entity)
        {
            ArgumentNullException.ThrowIfNull(entity);
            await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<int> CountAsync()
        {
            return await _dbSet.CountAsync();
        }

        public async Task DeleteAsync(T entity)
        {
            ArgumentNullException.ThrowIfNull(entity);
            _dbSet.Remove(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate, params string[] includes)
        {
            IQueryable<T> query = ApplyIncludes(_dbSet.AsQueryable(), includes);
            return await query.Where(predicate).ToListAsync();
        }

        public async Task<IEnumerable<T>> GetAllAsync(params string[] includes)
        {
            var query = ApplyIncludes(_dbSet.AsQueryable(), includes);
            return await query.ToListAsync();
        }

        public async Task<T?> GetByIdAsync(Guid id, params string[] includes)
        {
            var query = ApplyIncludes(_dbSet.AsQueryable(), includes);
            return await query.FirstOrDefaultAsync(e => EF.Property<Guid>(e, "Id") == id);
        }

        public async Task<T?> GetByIdAsync(int id, params string[] includes)
        {
            var query = ApplyIncludes(_dbSet.AsQueryable(), includes);
            return await query.FirstOrDefaultAsync(e => EF.Property<int>(e, "Id") == id);
        }

        public async Task UpdateAsync(T entity)
        {
            ArgumentNullException.ThrowIfNull(entity);
            _dbSet.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }

        private static IQueryable<T> ApplyIncludes(IQueryable<T> query, string[] includes)
        {
            foreach (var include in includes)
            {
                query = query.Include(include);
            }

            return query;
        }

        public async Task RemoveRangeAsync(IEnumerable<T> entities)
        {
            if (entities == null || !entities.Any()) return;

            _context.Set<T>().RemoveRange(entities);
            await Task.CompletedTask;
        }
    }
}
