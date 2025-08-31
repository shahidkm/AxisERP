using AxisERP.DTOs.UserDtos;
using AxisERP.Models;

namespace AxisERP.Repositories.AuthRepositories
{
    public interface IAuthRepository
    {
        Task<string> UserRegister(User user);
        Task<bool> VerifyEmail(string email);
        Task<User> VerifyUser(string email);
       
        Task<int> ForgetPasswordOtp(string otp, string email);
        Task<bool> VerifyForgetPasswordOtp(string otp, Guid userId);
        Task<bool> ChangePassword(string password,Guid userId);
    }
}
