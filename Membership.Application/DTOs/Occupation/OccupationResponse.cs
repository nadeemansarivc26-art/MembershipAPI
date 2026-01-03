namespace Membership.Application.DTOs.Occupation
{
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
