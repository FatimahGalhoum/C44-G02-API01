using E_Commerce.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Domain.Contracts
{
    public interface IGenericRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {

        Task<IEnumerable<TEntity>> GetAllAsync();
        Task<IEnumerable<TEntity>> GetAllAsync(ISpecifications<TEntity, TKey> specifications);

        Task<TEntity?> GetByIdAsync(TKey id);
        Task<TEntity?> GetByIdAsync(ISpecifications<TEntity, TKey> specifications);

        //No Need for async in this case we just add it to see the is 2 types of add, add and addasync. in caer EF Core will generate the Identity we need async otherwise, it will be added locally.
        Task AddAsync(TEntity entity); 
        void Update(TEntity entity);//There is no async version of update in EF Core. because it just change the state locally
        void Remove(TEntity entity);//There is no async version of delete in EF Core. because it just change the state locally

        Task<int> CountAsync(ISpecifications<TEntity, TKey> specifications);
    }
}
