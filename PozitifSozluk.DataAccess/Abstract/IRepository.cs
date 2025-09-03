using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace PozitifSozluk.DataAccess.Abstract
{
    public interface IRepository<T> where T : class
    {
        Task<List<T>> GetAllAsync();
        Task<T?> GetIdAsync(string id);
        Task<T?> FindOneAsync(Expression<Func<T, bool>> filterExpression);
        Task AddAsync(T entity);
        Task UpdateAsync(string id, T entity);
        Task DeleteAsync(string id);
        Task<List<T>> FilterAsync(Expression<Func<T, bool>> predicate);
    }
}