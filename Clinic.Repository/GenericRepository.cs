using Clinic.Core.Entities;
using Clinic.Core.RepositoriesContract;
using Clinic.Core.Specifications;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Clinic.Repository
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        private readonly ClinicDbContext _dbContext;

        public GenericRepository(ClinicDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IReadOnlyList<T>> GetAllAsync(ISpecifiaction<T> spec)
        
            //  => await _dbContext.Set<T>().ToListAsync();
          => await SpecificationEvaluator<T>.Query(_dbContext.Set<T>(), spec).ToListAsync();

        public async Task<T?> GetById(ISpecifiaction<T> spec)
            =>  SpecificationEvaluator<T>.Query(_dbContext.Set<T>(), spec).FirstOrDefault();

        public async Task AddAsync(T Entity)
        {
            await _dbContext.AddAsync(Entity);
            await _dbContext.SaveChangesAsync();
        }
        public void Delete(T Entitty)
            =>_dbContext.Remove(Entitty);
        public  void Update(T Entity)
        {
           _dbContext.Update(Entity);
           _dbContext.SaveChanges();
        }

        public async Task<IReadOnlyList<T>> GetAll()
            => await _dbContext.Set<T>().ToListAsync();


        public async Task<T?> GetById(int id)
            => await _dbContext.Set<T>().FindAsync(id);

        public async Task<int> CountAsync(Expression<Func<object, bool>> value)
         => await _dbContext.Set<T>().CountAsync(value);

        public async Task<T?> GetEntityWithSpecAsync(ISpecifiaction<T> spec)
        {
            return await SpecificationEvaluator<T>
               .Query(_dbContext.Set<T>(), spec)
               .FirstOrDefaultAsync();
        }
        public async Task<T?> GetAsync(Expression<Func<T, bool>> predicate)
        {
            return await _dbContext.Set<T>().FirstOrDefaultAsync(predicate);
        }

        public async Task<T?> GetFirstOrDefaultAsync(Expression<Func<T, bool>> predicate)
        {
            return await _dbContext.Set<T>().FirstOrDefaultAsync();
        }

        public async Task<T> GetCount()
        {
            return await _dbContext.Set<T>().FirstOrDefaultAsync();
        }
    }
}
