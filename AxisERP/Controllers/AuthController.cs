using AxisERP.DTOs.UserDtos;
using AxisERP.Services.AuthServices;
using Microsoft.AspNetCore.Mvc;

namespace AxisERP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _service;

        public AuthController(IAuthService authService)
        {
            _service = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> UserRegister([FromForm] UserRegisterDto userRegisterDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                bool exists = await _service.VerifyEmail(userRegisterDto.Email);
                if (exists)
                    return BadRequest("User already exists with the same email.");

                string result = await _service.UserRegister(userRegisterDto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> UserLogin([FromForm] UserLoginDto userLoginDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                LoginResponse response = await _service.LoginUser(userLoginDto);
                

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        [HttpPost("forget-password")]

        public async Task<IActionResult>ForgetPassword([FromForm]string email)
        {
            try
            {
                bool verify=await _service.VerifyEmail(email);
                if (verify)
                {
                    bool response = await _service.ForgetPassword(email);
                    if (!response)
                    {
                        return BadRequest("Failed to sent pin.");
                    }
                    return Ok("Otp sent to email.");
                }
                return BadRequest("User not found");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);            
            }

        }
        [HttpPost("validate-otp")]

        public async Task<IActionResult> VerifyForgetPasswordOtp([FromForm] string otp)
        {
            try
            {
                bool verified=await _service.VerifyForgetPasswordOtp(otp, Guid.Parse("BF27AEE0-4F47-4773-37B2-08DDDA127FCB"));
                if (!verified)
                {
                    return BadRequest("Failed to verify otp");
                }
                return Ok("Otp verified sucessfully");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("change-password")]

        public async Task<IActionResult>ChangePassword([FromForm] ChangePasswordDto dto)
        {
            try
            {
                if(string.IsNullOrEmpty(dto.Password) || string.IsNullOrEmpty(dto.ConfirmPassword)){
                    return BadRequest("Password and confirm password are required.");
                }
                if (dto.ConfirmPassword !=  dto.Password)
                {
                    return BadRequest("Confirm password is not matchs.");

                }
                bool response = await _service.ChangePassword(dto.Password, Guid.Parse("BF27AEE0-4F47-4773-37B2-08DDDA127FCB"));
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

    }
}