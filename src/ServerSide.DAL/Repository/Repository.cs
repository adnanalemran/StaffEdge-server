using Microsoft.EntityFrameworkCore;
using ServerSide.DAL.Data;
using ServerSide.DAL.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ServerSide.DAL.Repository
{
    public  class Repository<T> : IRepository<T> where T : class
    {
        private readonly AppDbContext _context;
        internal DbSet<T> dbSet;
        public Repository(AppDbContext db)
        {
            _context = db;
            this.dbSet = _context.Set<T>();
        }

        // common methods
        public async Task Save()
        {
            await _context.SaveChangesAsync();
        }

        public async Task Create(T entity)
        {
            await dbSet.AddAsync(entity);
        }
        
        public async Task<T> Get(Expression<Func<T, bool>>? filter = null, Func<IQueryable<T>, IQueryable<T>>? include = null)
        {
            IQueryable<T> query = dbSet;
            if (filter != null)
            {
                query = query.Where(filter);
            }
            if (include != null)
            {
                query = include(query);
            }
            return await query.FirstOrDefaultAsync();
        }
        
        public async Task<List<T>> GetAll(Expression<Func<T, bool>>? filter = null, Func<IQueryable<T>, IQueryable<T>>? include = null)
        {
            IQueryable<T> query = dbSet;
            if (filter != null)
            {
                query = query.Where(filter);
            }
            if (include != null)
            {
                query = include(query);
            }
            return await query.ToListAsync();
        }
        
        public async Task Remove(T entity)
        {
            dbSet.Remove(entity);
            await Task.CompletedTask;
        }
        
        public async Task Update(T entity, CancellationToken cancellationToken = default)
        {
            dbSet.Update(entity);
            await Task.CompletedTask;
        }
    }
}

 