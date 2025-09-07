using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using EM.Domain.Models;

namespace EM.Repository.Repositories
{
    // Abstract generic repository as requested. Concrete implementations should override methods.
    public abstract class RespositoryAbstrato<T> where T : class
    {
        public abstract void Add(T objeto);
        public abstract void Remove(T objeto);
        public abstract void Update(T objeto);
        public abstract IEnumerable<T> GetAll();
        public abstract IEnumerable<T> Get(Expression<Func<T, bool>> predicate);
    }
}
