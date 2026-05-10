using Clinic.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Clinic.Core.Specifications
{
    public interface ISpecifiaction<T> where T : class
    {
        public Expression<Func<T, bool>> Criteria { get; set;}
        public List<Expression<Func<T,object>>> Includes { get; set;}
    }
}
