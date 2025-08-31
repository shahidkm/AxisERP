using AxisERP.DTOs.UserDtos;
using AxisERP.Models;
using AxisERP.Repositories.AuthRepositories;
using AxisERP.Services.JwtServices;
using BCrypt.Net;
using AxisERP.Services.OtpServices;
namespace AxisERP.Services.AuthServices
{
    public class AuthService : IAuthService
    {
        private readonly IAuthRepository _repository;
        private readonly IJwtService _jwtService;
        private readonly OtpService _otpService;
        public AuthService(IAuthRepository authRepositories, IJwtService jwtService,OtpService otpService)
        {
            _repository = authRepositories;
            _jwtService = jwtService;
            _otpService = otpService;
        }

        public async Task<bool> VerifyEmail(string email)
        {
            try
            {
                return await _repository.VerifyEmail(email);
            }
            catch
            {
                return false;
            }
        }

        public async Task<string> UserRegister(UserRegisterDto userRegisterDto)
        {
           

            try
            {
                //string hashedPassword = BCrypt.Net.BCrypt.HashPassword(userRegisterDto.Password);

                User user = new User
                {
                    Fullname = userRegisterDto.Fullname,
                    Email = userRegisterDto.Email,
                    Password = userRegisterDto.Password
                };

                return await _repository.UserRegister(user);
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public async Task<LoginResponse> LoginUser(UserLoginDto userLoginDto)
        {
            User user = await _repository.VerifyUser(userLoginDto.Email);
            if (user == null)
            {
                return new LoginResponse { Message = "User does not exist", StatusCode = 400 };
            }

           
            if (userLoginDto.Password!=user.Password)
            {
                return new LoginResponse { Message = "Password does not match", StatusCode = 400 };
            }

            string token = await _jwtService.GenerateToken(user);

            return new LoginResponse
            {
                Message = "User logged in successfully",
                StatusCode = 200,
                Token = token,
                UserId = user.UserId,
                Fullname = user.Fullname,
                Email = user.Email
            };
        }
        public async Task<bool> ForgetPassword(string email)
        {
            var isOtpSend=await _otpService.ForgetPasswordSendOtp(email);
            if (isOtpSend)
            {
                return true;
            }
            return false;
        }

        public async Task<bool> VerifyForgetPasswordOtp(string otp,Guid userId)
        {
            bool verified=await _repository.VerifyForgetPasswordOtp(otp,userId);
            return verified;
        }
        public async Task<bool> ChangePassword(string password,Guid userId)
        {
           bool response=await _repository.ChangePassword(password,userId);
            return response;
        }
    }
}