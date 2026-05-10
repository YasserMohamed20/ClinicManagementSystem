using Clinic.Core.Entities;
using Clinic.Core.Specifications;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Clinic.Core.RepositoriesContract
{
    public interface IGenericRepository<T> where T : class
    {
        Task<IReadOnlyList<T>> GetAllAsync(ISpecifiaction<T> spec);
        Task<T?> GetById(ISpecifiaction<T> spec);
        Task<IReadOnlyList<T>> GetAll();
        Task<T?> GetById(int id);
        Task AddAsync(T Entity);
        void Delete(T Entitty);
        void Update(T Entity);
        Task<int> CountAsync(Expression< Func<object, bool>> value);
        Task<T> GetCount();
        Task<T> GetEntityWithSpecAsync(ISpecifiaction<T?> spec);
        Task<T?> GetFirstOrDefaultAsync(Expression<Func<T, bool>> predicate);
      
    }
}
