using ExpressHotel.Application.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace ExpressHotel.Infrastructure.Base
{
    public class BaseRepository<T, Context> : IRepository<T> 
        where T : class
        where Context : DbContext
    {
        private readonly Context _context;
        private readonly DbSet<T> _dbSet;

        public BaseRepository(Context context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public async Task AddAsync(T entity) => await _dbSet.AddAsync(entity);

        public async Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate) => await _dbSet.AnyAsync(predicate);

        public async Task<(IEnumerable<T> Items, int Quantity)> GetAllAsync(Expression<Func<T, bool>> filter = null, int? pageNumber = null, int? pageSize = null, Expression<Func<T, object>> orderBy = null, bool ascending = true, CancellationToken cancellationToken = default, bool tracking = true, params Expression<Func<T, object>>[] includes)
        {
            IQueryable<T> query = _dbSet;
            if (!tracking) query = query.AsNoTracking();
            if (filter != null) query = query.Where(filter);
            if (includes != null) foreach (var include in includes) query = query.Include(include);
            int totalCount = await query.CountAsync(cancellationToken);
            if (orderBy != null) query = ascending ? query.OrderBy(orderBy) : query.OrderByDescending(orderBy);
            if (pageNumber.HasValue && pageSize.HasValue)
            {
                int page = Math.Max(pageNumber.Value, 1);
                int size = Math.Max(pageSize.Value, 1);
                query = query.Skip((page-1) * size).Take(size);
            }
            var items = await query.ToListAsync(cancellationToken);
            return (items, totalCount);
        }

        public async Task<T?> GetAsync(Expression<Func<T, bool>> filter, bool tracking = true, CancellationToken cancellationToken = default, Expression<Func<T, object>>? include = null)
        {
            IQueryable<T> query = _dbSet;
            if (!tracking) query = query.AsNoTracking();
            if (include != null) query = query.Include(include);
            return await query.FirstOrDefaultAsync(filter, cancellationToken);
        }

        public void Remove(T entity) => _dbSet.Remove(entity);

        public void RemoveRange(IEnumerable<T> entities) => _dbSet.RemoveRange(entities);

        public async Task<int> SaveAsync(CancellationToken cancellationToken = default) => await _context.SaveChangesAsync(cancellationToken);

        public void Update(T entity) => _dbSet.Update(entity);
    }
}
