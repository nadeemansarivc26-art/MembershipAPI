namespace Membership.Application.DTOs.MemberCategories
{
    public class MemberCategoryResponse
    {
        public int Id { get; set; }
        public string CategoryName { get; set; }
        public bool? IsActive { get; set; }


        public MemberCategoryResponse()
        {

        }
        public MemberCategoryResponse(int id, string categoryName, bool isActive)
        {
            Id = id;
            CategoryName = categoryName;
            IsActive = isActive;
        }
    }
}
