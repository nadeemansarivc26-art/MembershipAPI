using Membership.Application.Interfaces;
using Membership.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Membership.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PrerequisitesController : ControllerBase
    {
        private readonly IPrerequisiteMasterService _memberCategoryService;
        private readonly ILocationMasterService _locationMasterService;
        public PrerequisitesController(IPrerequisiteMasterService memberCategoryMasterService, ILocationMasterService countryDetailsService)
        {

            _memberCategoryService = memberCategoryMasterService;
            _locationMasterService = countryDetailsService;
        }

        [HttpGet("location/masters")]
        public async Task<IActionResult> GetLocationMasters()
        {
            var result = await _locationMasterService.GetLocationMastersAsync();
            return Ok(result);
        }
        [HttpGet("master/membercategories")]
        public async Task<IActionResult> GetMembersCategories()
        {
            var result = await _memberCategoryService.GetMemberCategoriesAsync();
            if (result == null)
                return NotFound();
            return Ok(result);
        }
        [HttpGet("master/occupation")]
        public async Task<IActionResult> GetOccupationMasters()
        {
            var result = await _memberCategoryService.GetOccupationMasterAsync();
            if (result == null)
                return NotFound();
            return Ok(result);
        }
        [HttpGet("prerequisites/GetAllInfo")]
        public async Task<IActionResult> GetPrerequisiteMastersAsync()
        {
            //_logger.LogInformation("GetPrerequisiteMastersAsync API called");
            try
            {
                var result = await _memberCategoryService.GetPrerquisiteAsync(isAllDetails: true);
                return Ok(result);
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Unable to load required data. Please try again later.");
                return StatusCode(500);

            }

        }
    }
}
