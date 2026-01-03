using Membership.Domain.Interfaces;
using Membership.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Membership.Infrastructure.Repositories
{
    public class Repository<T> : IRepository<T> where T : BaseEntity
    {
        protected readonly AppDbContext _context;
        protected readonly DbSet<T> _dbSet;

        public Repository(AppDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public async Task<T?> GetByIdAsync(int id)
        {
            return await _dbSet.FindAsync(id);
        }
        //public async Task<T?> GetByEmailAsync(string email)
        //{
        //    //return await _dbSet.FindAsync(email.);
        //     return _dbSet.FirstOrDefaultAsync(u => u.Email == email); //Email = u.Email ?? string.Empty
        //}
        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
        }

        public async Task AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
        }

        public void Update(T entity)
        {
            _dbSet.Update(entity);
        }
        public async Task UpdateEntityFieldsAsync(object key, Dictionary<string, object> updatedValues)
        {
            // Create a stub entity with only the key
            var entity = Activator.CreateInstance<T>();
            var keyProperty = _context.Model.FindEntityType(typeof(T))?.FindPrimaryKey()?.Properties.First();

            entity!.GetType().GetProperty(keyProperty!.Name)?.SetValue(entity, key);

            // Attach entity to context
            _context.Attach(entity);

            // Loop through dictionary and mark properties as modified
            foreach (var kvp in updatedValues)
            {
                entity.GetType().GetProperty(kvp.Key)?.SetValue(entity, kvp.Value);
                _context.Entry(entity).Property(kvp.Key).IsModified = true;
            }

            await _context.SaveChangesAsync();
        }
        public void Remove(T entity)
        {
            _dbSet.Remove(entity);
        }

        
    }

}
