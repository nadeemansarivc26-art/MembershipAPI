using Membership.Application.DTOs.MemberPrerequisites;
using Membership.Domain.Entities;
using static Membership.Application.DTOs.MemberPrerequisites.MemberPrerequisitesResponse;

namespace Membership.Application.Interfaces
{
    public interface IPrerequisiteMasterService
    {
        Task<IEnumerable<MemberCategoriesResponse>> GetMemberCategoriesAsync();
        Task<IEnumerable<OccupationResponse>> GetOccupationMasterAsync();
        Task<LocationMasterResponse> GetPrerquisiteAsync(bool isAllDetails = false);
    }
}
