using AxisERP.DTOs.UserDtos;
using AxisERP.Models;
namespace AxisERP.Services.AuthServices
{
    public interface IAuthService
    {
        Task<string> UserRegister(UserRegisterDto userRegisterDto);
        Task<bool> VerifyEmail(string email);
   
        Task<LoginResponse> LoginUser(UserLoginDto userLoginDto);
        Task<bool> ForgetPassword(string email);
        Task<bool>VerifyForgetPasswordOtp(string otp,Guid userId);
        Task<bool> ChangePassword(string password,Guid userId);
       
    }
}
