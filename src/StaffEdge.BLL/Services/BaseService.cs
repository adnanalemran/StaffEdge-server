using StaffEdge.DAL.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;

namespace StaffEdge.BLL.Services
{
   
    public abstract class BaseService<TEntity> where TEntity : class
    {
        protected readonly IRepository<TEntity> Repository;
        protected readonly IUnitOfWork UnitOfWork;

        protected BaseService(IRepository<TEntity> repository, IUnitOfWork unitOfWork)
        {
            Repository = repository;
            UnitOfWork = unitOfWork;
        }

        
        protected async Task<TEntity?> GetEntityByIdAsync(int id, Func<IQueryable<TEntity>, IQueryable<TEntity>>? include = null)
        {
            return await Repository.Get(e => GetIdProperty(e).Equals(id), include);
        }

      
        protected async Task<List<TEntity>> GetAllEntitiesAsync(
            Expression<Func<TEntity, bool>>? filter = null,
            Func<IQueryable<TEntity>, IQueryable<TEntity>>? include = null)
        {
            return await Repository.GetAll(filter, include);
        }

 
        protected async Task<bool> CreateEntityAsync(TEntity entity, CancellationToken cancellationToken = default)
        {
            try
            {
                await Repository.Create(entity);
                return true;
            }
            catch
            {
                return false;
            }
        }

     
        protected async Task<bool> UpdateEntityAsync(TEntity entity, CancellationToken cancellationToken = default)
        {
            await Repository.Update(entity, cancellationToken);
            return await UnitOfWork.SaveChangesAsync(cancellationToken);
        }

       
        protected async Task<bool> DeleteEntityAsync(TEntity entity, CancellationToken cancellationToken = default)
        {
            try
            {
                await Repository.Remove(entity);
                return true;
            }
            catch
            {
                return false;
            }
        }

        
        protected async Task<bool> TogglePropertyAsync(
            int id,
            Action<TEntity> toggleAction,
            CancellationToken cancellationToken = default)
        {
            var entity = await GetEntityByIdAsync(id);
            if (entity == null) return false;

            toggleAction(entity);
            return await UpdateEntityAsync(entity, cancellationToken);
        }

       
        protected abstract int GetIdProperty(TEntity entity);
    }
}
