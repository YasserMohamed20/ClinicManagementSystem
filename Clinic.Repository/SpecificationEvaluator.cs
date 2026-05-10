using Clinic.Core.Entities;
using Clinic.Core.Specifications;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic.Repository
{
    public static class SpecificationEvaluator<T> where T : class
    {
        // dbcontext.set<T>().where(p=>p.id==Id).Include(p=>p.)
        public static IQueryable<T> Query(IQueryable<T> inputquery,ISpecifiaction<T> spec)
        {
            var query= inputquery;
            if(spec.Criteria is not null)
                query=query.Where(spec.Criteria);
            query= spec.Includes.Aggregate(query,(currentQuery,IncluseExpression)=>currentQuery.Include(IncluseExpression));
            return query;

        }
    }
}
