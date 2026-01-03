using Membership.Domain.Entities;

namespace Membership.Domain.Interfaces
{
    public interface ILoginRepository: IUserLookupRepository,IRepository<User>
    {
        
    }
}
