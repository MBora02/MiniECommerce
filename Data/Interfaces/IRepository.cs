using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace MiniECommerce.Data.Interfaces
{
    public interface IRepository<T> where T : class 
    {
        Task<List<T>> GetAllAsync();
        Task<T> GetByIdAsync(int id);
        Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate);

        Task AddAsync(T entity);

        void Update(T entity);

        void Delete(T entity);

        Task SaveAsync();
    }
}
