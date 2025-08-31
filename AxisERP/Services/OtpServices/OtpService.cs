
using AxisERP.Services.EmailServices;
using AxisERP.Repositories.AuthRepositories;
using System.Security.Cryptography;
namespace AxisERP.Services.OtpServices
{
    public class OtpService
    {

    
        private readonly EmailService _emailService;
        private readonly IAuthRepository _authRepository;

        public OtpService( EmailService resendEmailService,IAuthRepository authRepository)
        {
           
            _emailService = resendEmailService;
            _authRepository = authRepository;
        }


        public async Task<bool> ForgetPasswordSendOtp(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            // Use a secure random number generator
            var otp = GenerateSecureOtp();

            var saved = await _authRepository.ForgetPasswordOtp(otp, email);
            if (saved==0)
                return false;

            var html = $"<h3>Your OTP is: {otp}</h3>";
            var emailSent = await _emailService.SendEmailAsync(email, "Your OTP Code", html);

            return emailSent;
        }

        // Secure OTP generator
        private string GenerateSecureOtp()
        {
            using var rng = RandomNumberGenerator.Create();
            var bytes = new byte[4];
            rng.GetBytes(bytes);
            var number = BitConverter.ToUInt32(bytes, 0) % 900000 + 100000;
            return number.ToString();
        }


        public async Task<bool> SendOtp(string email)
        {
            var otp = new Random().Next(100000, 999999).ToString();

            //var addonDb=await _authRepository.ForgetPasswordOtp(otp,email);
            var addonDb = true;
            if (addonDb)
            {

                var html = $"<h3>Your OTP is: {otp}</h3>";
                await _emailService.SendEmailAsync(email, "Your OTP Code", html);

                return true;
            }
            return false;
        }


        //public async Task<bool> VerifyOtpAsync(string email, string otp)
        //{
        //    var storedOtp = await _cache.GetStringAsync(email);
        //    return storedOtp == otp;
        //}





    }
}
