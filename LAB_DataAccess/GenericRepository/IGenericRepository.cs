
using LAB_DataAccess.Entities;
using Microsoft.Extensions.Configuration;
using System.Linq.Expressions;

namespace LAB_DataAccess.GenericRepository
{
    /// <summary>
    /// Generic repository for CRUD operations.
    /// </summary>
    public interface IGenericRepository<TEntity, TKey>
        where TEntity : class
    {
        /// <summary>
        /// Get all records.
        /// </summary>
        Task<IEnumerable<TEntity>> GetAllAsync(bool asNoTracking = false);

        /// <summary>
        /// Get entity by ID.
        /// </summary>
        Task<TEntity?> GetByIdAsync(TKey id);

        /// <summary>
        /// Add entity.
        /// </summary>
        Task<TEntity> AddAsync(TEntity entity);

        Task RemoveRange(IEnumerable<TEntity> entities);

        /// <summary>
        /// Add multiple entities.
        /// </summary>
        Task<IEnumerable<TEntity>> AddRangeAsync(IEnumerable<TEntity> entities);

        /// <summary>
        /// Update entity.
        /// </summary>
        Task<TEntity> UpdateAsync(TEntity entity);

        /// <summary>
        /// Delete entity by ID.
        /// </summary>
        Task<bool> DeleteAsync(TKey id);
        //Task<bool> DeleteAsync(Expression<Func<TEntity, bool>> condition, TEntity id);
        
        /// <summary>
        /// Check if entity exists.
        /// </summary>
        Task<bool> ExistsAsync(TKey id);
        Task<bool> ExistsAsync(Expression<Func<TEntity, bool>> condition);

        /// <summary>
        /// Find single entity matching condition.
        /// </summary>
        Task<TEntity?> FindAsync(
            Expression<Func<TEntity, bool>> predicate,
            string[]? includes = null,
            bool asNoTracking = false);

        /// <summary>
        /// Find all entities matching condition.
        /// </summary>
        Task<IEnumerable<TEntity>> FindAllAsync(
            Expression<Func<TEntity, bool>> predicate,
            string[]? includes = null,
            int? skip = null,
            int? take = null,
            Expression<Func<TEntity, object>>? orderBy = null,
            bool orderByDescending = true,
            bool asNoTracking = false);
        Task<IEnumerable<TEntity>> FindAllAsync(ISpecification<TEntity> specification);

        /// <summary>
        /// Count entities matching condition.
        /// </summary>
        Task<int> CountAsync(Expression<Func<TEntity, bool>>? predicate = null);
        IQueryable<TEntity> GetAllAsQueryable(bool asNoTracking = false);
        Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate);
        Task<int> ExecuteSqlRawAsync(string sql, params object[] parameters);

    }
}
