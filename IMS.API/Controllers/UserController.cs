using IMS.Application.Contracts;
using IMS.Application.DTO.Request;
using Microsoft.AspNetCore.Mvc;

namespace IMS.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly ILogger<UserController> _logger;

        public UserController(ILogger<UserController> logger, IUserService userService)
        {
            _userService = userService;
            _logger = logger;
        }


        [HttpPost]
        [Route("/signup")]
        public  async Task<IActionResult>  Signup([FromBody] SignupRequest req)
        {
            var result = await _userService.SignUpAsync(req);

            // Write mapping for service to api response 
            
            return Ok(result);
        }

        [HttpPost]
        [Route("/login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest req)
        {
            return null;
        }

        //[HttpPost(Name = "logout")]
        //public async Task<IActionResult> Logout()
        //{
        //    return null;
        //}

        //[HttpPost(Name = "google-login")]
        //public async Task<IActionResult> GoogleLogin()
        //{
        //    return null;
        //}

        //[HttpPost(Name = "facebook-login")]
        //public async Task<IActionResult> FacebookLogin()
        //{
        //    return null;
        //}

        //[HttpPost(Name = "microsoft-login")]
        //public async Task<IActionResult> MicrosoftLogin()
        //{
        //    return null;
        //}

        //[HttpPost(Name = "send-otp")]
        //public async Task<IActionResult> SendOtp()
        //{
        //    return null;
        //}

        //[HttpPost(Name = "verify-otp")]
        //public async Task<IActionResult> VerifyOtp()
        //{
        //    return null;
        //}

        //[HttpPost(Name = "forgot-password")]
        //public async Task<IActionResult> ForgotPassword()
        //{
        //    return null;
        //}

        //[HttpPost(Name = "reset-password")]
        //public async Task<IActionResult> ResetPassword()
        //{
        //    return null;
        //}

        //[HttpPost(Name = "refresh-token")]
        //public async Task<IActionResult> RefreshToken()
        //{
        //    return null;
        //}

        //[HttpPost(Name = "change-password")]
        //public async Task<IActionResult> ChangePassword()
        //{
        //    return null;
        //}

        //[HttpGet(Name = "profile")]
        //public async Task<IActionResult> Profile()
        //{
        //    return null;
        //}
        //[HttpPut(Name = "update-profile")]
        //public async Task<IActionResult> UpdateProfile()
        //{
        //    return null;
        //}

        //[HttpGet(Name = "users")]
        //public async Task<IActionResult> Users()
        //{
        //    return null;
        //}
        //[HttpPut(Name = "users/{id}")]
        //public async Task<IActionResult> UpdateUser(Guid id)
        //{
        //    return null;
        //}

        //[HttpDelete(Name = "users/{id}")]
        //public async Task<IActionResult> DeleteUser(Guid id)
        //{
        //    return null;
        //}
    }
}
