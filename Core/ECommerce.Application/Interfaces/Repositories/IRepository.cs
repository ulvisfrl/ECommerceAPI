using ECommerce.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.Interfaces.Repositories
{
    public interface IRepository<T> where T : BaseEntity
    {
        IQueryable<T> GetAll(bool tracking = false);
        Task<T?> GetByIdAsync(Guid id, bool tracking = false);
        Task AddAsync(T entity);
        void Update(T entity);
        void Delete(T entity);
    }
}
