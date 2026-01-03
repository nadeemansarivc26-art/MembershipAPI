using Membership.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Membership.Domain.Interfaces
{
    public interface IUserLookupRepository
    {
        Task<User?> GetByEmailAsync(string email);
    }
}
