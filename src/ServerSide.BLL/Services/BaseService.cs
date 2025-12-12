using ServerSide.DAL.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;

namespace ServerSide.BLL.Services
{
    /// <summary>
    /// Base service class providing common CRUD operations and reusable helper methods.
    /// </summary>
    public abstract class BaseService<TEntity> where TEntity : class
    {
        protected readonly IRepository<TEntity> Repository;
        protected readonly IUnitOfWork UnitOfWork;

        protected BaseService(IRepository<TEntity> repository, IUnitOfWork unitOfWork)
        {
            Repository = repository;
            UnitOfWork = unitOfWork;
        }

        /// <summary>
        /// Gets an entity by ID with optional includes.
        /// Uses expression-based ID filter for EF translation.
        /// </summary>
        protected async Task<TEntity?> GetEntityByIdAsync(int id, Func<IQueryable<TEntity>, IQueryable<TEntity>>? include = null)
        {
            var idExpression = GetIdFilterExpression(id);
            return await Repository.Get(idExpression, include);
        }

        /// <summary>
        /// Gets all entities with optional filter and includes.
        /// </summary>
        protected async Task<List<TEntity>> GetAllEntitiesAsync(
            Expression<Func<TEntity, bool>>? filter = null,
            Func<IQueryable<TEntity>, IQueryable<TEntity>>? include = null)
        {
            return await Repository.GetAll(filter, include);
        }

        /// <summary>
        /// Creates an entity and saves changes through UnitOfWork.
        /// </summary>
        protected async Task<bool> CreateEntityAsync(TEntity entity, CancellationToken cancellationToken = default)
        {
            try
            {
                await Repository.Create(entity);
                return await UnitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Updates an entity and saves changes through UnitOfWork.
        /// </summary>
        protected async Task<bool> UpdateEntityAsync(TEntity entity, CancellationToken cancellationToken = default)
        {
            await Repository.Update(entity, cancellationToken);
            return await UnitOfWork.SaveChangesAsync(cancellationToken);
        }

        /// <summary>
        /// Deletes an entity and saves changes through UnitOfWork.
        /// </summary>
        protected async Task<bool> DeleteEntityAsync(TEntity entity, CancellationToken cancellationToken = default)
        {
            try
            {
                await Repository.Remove(entity);
                return await UnitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Toggles a boolean property on an entity.
        /// </summary>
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

        /// <summary>
        /// Abstract method to provide the expression for filtering by ID.
        /// This returns an Expression that EF can translate to SQL.
        /// Example: entity => entity.Id == id
        /// </summary>
        protected abstract Expression<Func<TEntity, bool>> GetIdFilterExpression(int id);
    }
}

