using Membership.Domain.Entities;

namespace Membership.Domain.Interfaces
{
    public interface IRepository<T> where T : BaseEntity
    {
        Task<T?> GetByIdAsync(int id);
        //Task<T?> GetByEmailAsync(string email);
        Task<IEnumerable<T>> GetAllAsync();
        Task AddAsync(T entity);
        void Update(T entity);
        Task UpdateEntityFieldsAsync(object key, Dictionary<string, object> updatedValues);
        void Remove(T entity);
    }
    public abstract class BaseEntity
    {
        public Guid Id { get; set; } 
    }

}
