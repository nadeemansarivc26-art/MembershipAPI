using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Membership.Application.DTOs.MemberPrerequisites
{
    public class MemberPrerequisitesResponse
    {
        public MemberPrerequisitesResponse() { }
        public class MemberCategoriesResponse
        {
            public int Id { get; set; }
            public string CategoryName { get; set; }
            public bool? IsActive { get; set; }


            public MemberCategoriesResponse()
            {

            }
            public MemberCategoriesResponse(int id, string categoryName, bool isActive)
            {
                Id = id;
                CategoryName = categoryName;
                IsActive = isActive;
            }

        }
        public class OccupationResponse
        {
            public int OccupationId { get; set; }
            public string OccupationName { get; set; }

            public OccupationResponse()
            {

            }
            public OccupationResponse(int occupationId, string occupationName)
            {
                OccupationId = occupationId;
                OccupationName = occupationName;
            }
        }
    }
}