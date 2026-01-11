using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Persistence
{
    internal static class SpecificationsEvaluator
    {
        //_dbContext.Set<TEntity>
        //Include(P => P.ProductType).Include(P => P.BrandType)
        public static IQueryable<TEntity> CreateQuery<TEntity, TKey>(IQueryable<TEntity> entryPoint
            , ISpecifications<TEntity, TKey> specifications) where TEntity : BaseEntity<TKey>
        {
            var query = entryPoint;

            //check if specification is not null
            if(specifications is not null)
            {
                #region Criteria
                //Set Criteria
                if (specifications.Criteria is not null)
                {
                    query = query.Where(specifications.Criteria);//_dbContext.Set<TEntity>.Where()
                }
                #endregion

                #region Includes

                //check if speculations.IncludeSpecifications is not null and has data
                if (specifications.IncludeExpressions is not null && specifications.IncludeExpressions.Any())
                {



                    //Set Includes
                    ////using foreach
                    //foreach(var includeExp in specifications.IncludeExpressions)
                    //{
                    //    query = query.Include(includeExp);
                    //}

                    //using aggregate which is better than foreach because in foreach you can add something else any command in its body
                    query = specifications.IncludeExpressions.Aggregate(query, (currentQuery
                        , IncludeExp) => currentQuery.Include(IncludeExp));
                    //seed : query = _dbContext.Set<TEntity>
                    //currentQuery = _dbContext.Set<TEntity>.Include(P => P.ProductType)
                    //currentQuery =  dbContext.Set<TEntity>.Include(P => P.ProductType).Include(P => P.BrandType) 

                }
                #endregion

                #region Sorting

                if (specifications.OrderBy is not null)
                {
                    query = query.OrderBy(specifications.OrderBy);
                }

                if (specifications.OrderByDescending is not null)
                {
                    query = query.OrderByDescending(specifications.OrderByDescending);
                }

                #endregion

                #region Pagination
                if (specifications.IsPaginated)
                {
                    query = query.Skip(specifications.Skip).Take(specifications.Take);
                }
                #endregion
            }

            return query;
        }
    }
}
