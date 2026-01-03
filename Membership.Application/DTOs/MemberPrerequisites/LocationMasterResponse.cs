using Membership.Application.DTOs.MemberCategories;
using Membership.Application.DTOs.Occupation;
using Membership.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Membership.Application.DTOs.MemberPrerequisites
{
    public class LocationMasterResponse
    {
        public List<Country> Countries { get; set; }
        public List<State> States { get; set; }
        public List<District> Districts { get; set; }

        public List<OccupationResponse> Occupations { get; set; }
        public List<MemberCategoryResponse> MemberCategories { get; set; }

    }

    public class Country
    {
        public int CountryId { get; set; }
        public string CountryName { get; set; }

        public Country()
        {

        }
        public Country(int countryId, string countryName)
        {
            CountryId = countryId;
            CountryName = countryName;
        }
    }
    public class State
    {
        public int StateId { get; set; }
        public string StateName { get; set; }
        public int CountryId { get; set; }

        public State()
        {

        }
        public State(int StateId, string StateName, int countryId)
        {
            StateId = StateId;
            StateName = StateName;
            CountryId = countryId;
        }
    }
    public class District
    {
        public int DistrictId { get; set; }
        public string DistrictName { get; set; }
        public int StateId { get; set; }
        public District()
        {

        }
        public District(int districtId, string districtName, int stateId)
        {
            DistrictId = districtId;
            DistrictName = districtName;
            StateId = stateId;
        }
    }
}
