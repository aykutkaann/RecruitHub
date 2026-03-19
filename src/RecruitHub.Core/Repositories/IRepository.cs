using RecruitHub.Core.Common;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace RecruitHub.Core.Repositories
{
    public interface IRepository<T> where  T : BaseEntity
    {
        Task<IEnumerable<T>> GetAllAsync();
        

        Task<T?> GetByIdAsync(Guid id);
        Task AddAsync(T entity);
        Task SaveChangesAsync();
        void Update(T entity);
        void Delete(T entity);
    }
}
