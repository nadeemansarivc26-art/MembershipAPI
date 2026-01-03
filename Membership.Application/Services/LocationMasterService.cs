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

namespace Membership.Application.Services
{
    public class LocationMasterService : ILocationMasterService
    {
        private readonly ICountryRepository _countryRepository;
        private readonly IStateRepository _stateRepository;
        private readonly IDistrictRepository _districtRepository;

        public LocationMasterService(
            ICountryRepository countryRepository,
            IStateRepository stateRepository,
            IDistrictRepository districtRepository
            )
        {
            _countryRepository = countryRepository;
            _stateRepository = stateRepository;
            _districtRepository = districtRepository;

        }
        public async Task<LocationMasterResponse> GetLocationMastersAsync()
        {
            var countries = await _countryRepository.GetAllAsync();
            var states = await _stateRepository.GetAllAsync();
            var districts = await _districtRepository.GetAllAsync();

            var response = new LocationMasterResponse
            {
                Countries = countries.Select(c => new Country
                {
                    CountryId = c.Id,
                    CountryName = c.CountryName
                }).ToList(),

                States = states.Select(s => new State
                {
                    StateId = s.Id,
                    StateName = s.StateName,
                    CountryId = s.CountryId
                }).ToList(),

                Districts = districts.Select(d => new District
                {
                    DistrictId = d.Id,
                    DistrictName = d.DistrictName,
                    StateId = d.StateId
                }).ToList()
            };

            return response;
        }
        
    }

}

