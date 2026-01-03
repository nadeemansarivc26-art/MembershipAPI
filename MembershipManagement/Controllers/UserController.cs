using Membership.Application.DTOs.Member;
using Membership.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Membership.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] UserRequestDto userDto)
        {
            var user = await _userService.RegisterUserAsync(userDto);
            return Ok(new { Message = "User registered. Please check your email for verification link." });
        }
        
        [HttpGet("verify/{email}/{verificationCode}")]
        public async Task<IActionResult> Verify(string email, string verificationCode)
        {
            var result = await _userService.VerifyUserAsync(email, verificationCode);
            if (!result) return BadRequest("Invalid verification code.");
            return Ok("User verified successfully.");
        }

        [HttpGet("forgotpassword/{email}")]
        [AllowAnonymous]
        public async Task<IActionResult> ForgotPassword(string email)
        {
            var result = await _userService.ForgotPassword(email);
            if (result ==null) return BadRequest("Invalid email/username.");
            //return Ok("User verified successfully.");
            return Ok(new { Message = "Please check your email and reset password by provided link.", result.ReferenceUrl });
        }

        [HttpPost("resetpassword")]
        [AllowAnonymous]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequestDto request)
        {            
            var result = await _userService.ResetPassword(request);

            if (result == null || result.Message == null) return BadRequest("Invalid activation code.");
            return Ok("User verified successfully.");
        }

        [HttpPost("changePassword")]
        [AllowAnonymous]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequestDto request)
        {
            var result = await _userService.ChangePassword(request);
            if (result == null || result.Message == null) return BadRequest("Invalid Password code.");
            return Ok("Password successfully Change.");
        }
        // Need to have a JWT Token
        [HttpGet("changePassword/{email}/{verificationCode}")]
        public async Task<IActionResult> ChangePassword(string email, string activationCode)
        {
            var result = await _userService.VerifyUserAsync(email, activationCode);
            if (!result) return BadRequest("Invalid verification code.");
            return Ok("User verified successfully.");
        }

        //[HttpPost("{userId}/upload-photo")]
        //public async Task<IActionResult> UploadPhoto(string email, IFormFile photo)
        //{
        //    if (photo == null || photo.Length == 0)
        //        return BadRequest("No file uploaded.");


        //    var userId = Guid.NewGuid(); // Need to remove later, it will get based user email from context
        //    // Example: save to wwwroot/images
        //    var filePath = Path.Combine("wwwroot/images", $"{userId}_{photo.FileName}");

        //    using (var stream = new FileStream(filePath, FileMode.Create))
        //    {
        //        await photo.CopyToAsync(stream);
        //    }

        //    // Update DB with path
        //    // Please uncomment the below code
        //    //var user = await _userRepository.UploadProfilePhotoAsync(email, filePath);
        //    //if (user == null) return NotFound();

        //    return Ok(new { photoUrl = filePath });
        //}

    }

}
