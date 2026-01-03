using Membership.Application.DTOs.MemberPrerequisites;
using Membership.Domain.Interfaces;

namespace Membership.Application.Interfaces
{
    public interface ILocationMasterService
    {
        Task<LocationMasterResponse> GetLocationMastersAsync();       
    }
}
