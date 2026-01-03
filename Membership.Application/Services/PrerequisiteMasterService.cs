using Membership.Application.DTOs.MemberPrerequisites;
using Membership.Application.Interfaces;
using Membership.Domain.Entities;
using Membership.Domain.Interfaces;
using Membership.Infrastructure.Repositories;
using Membership.Infrastructure.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Membership.Application.DTOs.MemberPrerequisites.MemberPrerequisitesResponse;

namespace Membership.Application.Services
{
    public class PrerequisiteMasterService : IPrerequisiteMasterService
    {

        private readonly IMemberCategoryRepository _memCategoryRepo;
        private readonly ILocationMasterService _locationMasterService;
        public readonly ICountryRepository _countryRepository;
        private readonly IStateRepository _stateRepository;
        private readonly IDistrictRepository _districtRepository;
        private readonly JwtTokenGenerator _jwtToken;
        public PrerequisiteMasterService(IMemberCategoryRepository memberCategoryMasterService,
            ILocationMasterService locationMasterService,
            ICountryRepository countryRepository,
            IStateRepository stateRepository,
            IDistrictRepository districtRepository,
            JwtTokenGenerator jwtToken)
        {
            _memCategoryRepo = memberCategoryMasterService;
            _locationMasterService = locationMasterService;
            _countryRepository = countryRepository;
            _stateRepository = stateRepository;
            _districtRepository = districtRepository;
            _jwtToken = jwtToken;
        }

        public async Task<IEnumerable<MemberCategoriesResponse>> GetMemberCategoriesAsync()
        {
            var result = await _memCategoryRepo.GetAllMemberCategoriesAsync();
            var mappedResult = result?.Select(mc => new MemberCategoriesResponse
            {
                Id = mc.Id,
                CategoryName = mc.CategoryName,
                IsActive = mc.IsActive
            });
            if (mappedResult == null)
            {
                return null;
            }
            return mappedResult;
        }
        public async Task<IEnumerable<OccupationResponse>> GetOccupationMasterAsync()
        {
            var result = await _memCategoryRepo.GetAllOccupationMasterAsync();
            var mappedResult = result?.Select(oc => new OccupationResponse
            {
                OccupationId = oc.Id,
                OccupationName = oc.OccupationName
            });
            if (mappedResult == null)
            {
                return null;
            }
            return mappedResult;
        }
        public async Task<LocationMasterResponse> GetPrerquisiteAsync(bool isAllDetails = false)
        {
            var memberCategoryList = await _memCategoryRepo.GetAllMemberCategoriesAsync();
            var occupationMasterList = await _memCategoryRepo.GetAllOccupationMasterAsync();
            var countriesTask = await   _countryRepository.GetAllAsync();
            var statesTask = await _stateRepository.GetAllAsync();
            var districtsTask = await _districtRepository.GetAllAsync();

            var response = new LocationMasterResponse
            {
                Countries = (countriesTask).Select(c => new Country
                {
                    CountryId = c.Id,
                    CountryName = c.CountryName
                }).ToList(),

                States = (statesTask).Select(s => new State
                {
                    StateId = s.Id,
                    StateName = s.StateName,
                    CountryId = s.CountryId
                }).ToList(),

                Districts = (districtsTask).Select(d => new District
                {
                    DistrictId = d.Id,
                    DistrictName = d.DistrictName,
                    StateId = d.StateId
                }).ToList()
            };

            if (isAllDetails)
            {                
                response.Occupations = occupationMasterList.Select(o => new DTOs.Occupation.OccupationResponse
                {
                    OccupationId = o.Id,
                    OccupationName = o.OccupationName
                }).ToList();

                response.MemberCategories = memberCategoryList.Select(m => new DTOs.MemberCategories.MemberCategoryResponse
                {
                    Id = m.Id,
                    CategoryName = m.CategoryName,
                    IsActive = m.IsActive
                }).ToList();                
            }

            return response;
        }
    }
}
